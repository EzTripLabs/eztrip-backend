namespace Shared.Kernel.Email.Models;

public sealed record EmailSendResult
{
    public bool Success { get; init; }
    public Guid MessageId { get; init; }
    public string? Error { get; init; }
    public bool IsTransientError { get; init; }

    public static EmailSendResult Ok(Guid messageId) => new()
    {
        Success = true,
        MessageId = messageId
    };

    public static EmailSendResult Fail(Guid messageId, string error, bool isTransient = true) => new()
    {
        Success = false,
        MessageId = messageId,
        Error = error,
        IsTransientError = isTransient
    };
}
