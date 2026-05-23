namespace Shared.Observability;

public static class TelemetryTags
{
    public const string JobId = "hangfire.job.id";
    public const string JobType = "hangfire.job.type";
    public const string JobMethod = "hangfire.job.method";
    public const string JobDuration = "hangfire.job.duration_ms";

    public const string RequestType = "request.type";
    public const string RequestName = "request.name";

    public const string SignalrEvent = "signalr.event";
    public const string SignalrEventType = "signalr.event_type";

    public const string EmailType = "email.type";
    public const string EmailRecipient = "email.recipient";
    public const string EmailMessageId = "email.message_id";
    public const string EmailAttempt = "email.attempt";

    public const string ParticipantFound = "participant.found";
    public const string ParticipantTripId = "participant.trip_id";
    public const string ParticipantUserId = "participant.user_id";
}
