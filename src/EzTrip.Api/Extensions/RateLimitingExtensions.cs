using System.Threading.RateLimiting;
using Shared.Kernel.Settings;

namespace EzTrip.Api.Extensions;

public static class RateLimitingExtensions
{
    public static IServiceCollection AddRateLimiting(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var settings = configuration
            .GetSection("RateLimiting")
            .Get<RateLimitingSettings>();

        if (settings?.Enabled == false)
            return services;

        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

            options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
            {
                if (ShouldBypassRateLimiting(context))
                    return RateLimitPartition.GetNoLimiter("bypass");

				var userId = context.GetUserId().ToString();

                if (!string.IsNullOrWhiteSpace(userId))
                {
                    return RateLimitPartition.GetSlidingWindowLimiter(
                        $"user:{userId}",
                        _ => new SlidingWindowRateLimiterOptions
                        {
                            PermitLimit = 180,
                            Window = TimeSpan.FromMinutes(1),
                            SegmentsPerWindow = 6,
                            AutoReplenishment = true
                        });
                }

                var ip = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
                return RateLimitPartition.GetSlidingWindowLimiter(
                    $"ip:{ip}",
                    _ => new SlidingWindowRateLimiterOptions
                    {
                        PermitLimit = 80,
                        Window = TimeSpan.FromMinutes(1),
                        SegmentsPerWindow = 6,
                        AutoReplenishment = true
                    });
            });

            options.AddPolicy("Auth", context =>
                RateLimitPartition.GetSlidingWindowLimiter(
                    context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    _ => new SlidingWindowRateLimiterOptions
                    {
                        PermitLimit = 20,
                        Window = TimeSpan.FromMinutes(1),
                        SegmentsPerWindow = 6,
                        AutoReplenishment = true
                    }));

            options.AddPolicy("AuthStrict", context =>
                RateLimitPartition.GetSlidingWindowLimiter(
                    context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    _ => new SlidingWindowRateLimiterOptions
                    {
                        PermitLimit = 6,
                        Window = TimeSpan.FromMinutes(1),
                        SegmentsPerWindow = 6,
                        AutoReplenishment = true
                    }));

            options.AddPolicy("AuthEmail", context =>
                RateLimitPartition.GetSlidingWindowLimiter(
                    context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    _ => new SlidingWindowRateLimiterOptions
                    {
                        PermitLimit = 2,
                        Window = TimeSpan.FromMinutes(1),
                        SegmentsPerWindow = 6,
                        AutoReplenishment = true
                    }));

            options.AddPolicy("AiGeneration", context =>
            {
				var userId = context.GetUserId().ToString() ?? "anonymous";

                return RateLimitPartition.GetSlidingWindowLimiter(
                    $"ai:{userId}",
                    _ => new SlidingWindowRateLimiterOptions
                    {
                        PermitLimit = 5,
                        Window = TimeSpan.FromMinutes(1),
                        SegmentsPerWindow = 6,
                        AutoReplenishment = true
                    });
            });

            options.OnRejected = async (context, cancellationToken) =>
            {
                context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                context.HttpContext.Response.ContentType = "application/json";

                var retryAfter = 60;

                if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out TimeSpan retryAfterTs))
                    retryAfter = (int)retryAfterTs.TotalSeconds;

                context.HttpContext.Response.Headers.RetryAfter = retryAfter.ToString();

                await context.HttpContext.Response.WriteAsJsonAsync(
                    new
                    {
                        type = "RateLimitExceeded",
                        title = "Too many requests",
                        status = 429,
                        detail = $"Too many requests. Please wait {retryAfter} seconds before trying again.",
                        retryAfterSeconds = retryAfter
                    },
                    cancellationToken);
            };
        });

        return services;
    }

    private static bool ShouldBypassRateLimiting(HttpContext context)
    {
        var path = context.Request.Path.Value;

        if (string.IsNullOrEmpty(path))
            return false;

        return path.StartsWith("/hubs", StringComparison.OrdinalIgnoreCase)
            || path.StartsWith("/hangfire", StringComparison.OrdinalIgnoreCase)
            || path.StartsWith("/scalar", StringComparison.OrdinalIgnoreCase)
            || path.StartsWith("/openapi", StringComparison.OrdinalIgnoreCase)
            || string.Equals(path, "/docs", StringComparison.OrdinalIgnoreCase)
            || string.Equals(path, "/swagger", StringComparison.OrdinalIgnoreCase);
    }
}
