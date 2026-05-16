namespace Shared.Kernel.Email.Models;

public enum EmailTrackingStatus
{
    Queued,
    Sent,
    Failed,
    DeadLettered
}
