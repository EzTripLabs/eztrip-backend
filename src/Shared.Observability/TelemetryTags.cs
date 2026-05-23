namespace Shared.Observability;

public static class TelemetryTags
{
    public const string JobId = "hangfire.job.id";
    public const string JobType = "hangfire.job.type";
    public const string JobMethod = "hangfire.job.method";
    public const string JobDuration = "hangfire.job.duration_ms";

    public const string RequestType = "request.type";
    public const string RequestName = "request.name";
}
