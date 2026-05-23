using System.Diagnostics.Metrics;

namespace Shared.Observability;

public static class TelemetryMeters
{
    private static readonly Meter HangfireMeter = new(TelemetryConstants.HangfireMeterName);

    public static readonly Counter<long> JobsStarted =
        HangfireMeter.CreateCounter<long>("hangfire.jobs.started");

    public static readonly Counter<long> JobsCompleted =
        HangfireMeter.CreateCounter<long>("hangfire.jobs.completed");

    public static readonly Counter<long> JobsFailed =
        HangfireMeter.CreateCounter<long>("hangfire.jobs.failed");

    public static readonly Histogram<double> JobDuration =
        HangfireMeter.CreateHistogram<double>("hangfire.job.duration", unit: "ms");
}
