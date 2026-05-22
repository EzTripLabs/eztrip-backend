namespace Shared.Kernel.Email.Models;

public enum EmailTrackingStatus
{
    Queued = 1,
    Sent = 2,
    Skipped = 3,
    Failed = 4,
    DeadLettered= 5,
}
