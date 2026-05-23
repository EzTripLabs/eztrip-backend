using Hangfire;
using Microsoft.Extensions.DependencyInjection;

namespace Trips.Infrastructure.Observability.Hangfire;

public static class HangfireTelemetryExtensions
{
    public static IServiceCollection AddHangfireTelemetry(this IServiceCollection services)
    {
        services.AddSingleton<HangfireTelemetryFilter>();
        return services;
    }

    public static void UseHangfireTelemetry(this IServiceProvider provider)
    {
        var filter = provider.GetRequiredService<HangfireTelemetryFilter>();
        GlobalJobFilters.Filters.Add(filter);
    }
}
