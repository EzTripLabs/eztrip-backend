using Hangfire;
using Microsoft.Extensions.DependencyInjection;

namespace Trips.Infrastructure.Observability.Hangfire;

public static class HangfireTelemetryExtensions
{
    public static IServiceCollection AddHangfireTelemetry(this IServiceCollection services)
    {
        services.AddSingleton<HangfireTelemetryFilter>();
        services.AddSingleton<HangfireTraceContextFilter>();
        return services;
    }

    public static void UseHangfireTelemetry(this IServiceProvider provider)
    {
        var telemetryFilter = provider.GetRequiredService<HangfireTelemetryFilter>();
        var traceFilter = provider.GetRequiredService<HangfireTraceContextFilter>();
        GlobalJobFilters.Filters.Add(telemetryFilter);
        GlobalJobFilters.Filters.Add(traceFilter);
    }
}
