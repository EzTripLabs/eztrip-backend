using System.Diagnostics;

namespace Shared.Observability;

public static class TelemetryActivitySources
{
    public static readonly ActivitySource Hangfire = new(TelemetryConstants.HangfireSourceName);
    public static readonly ActivitySource Application = new(TelemetryConstants.ApplicationSourceName);
}
