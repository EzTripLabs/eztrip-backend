namespace Shared.Kernel.Email.Models;

public sealed class EmailMessage
{
    public Guid MessageId { get; init; } = Guid.CreateVersion7();
    public EmailType Type { get; init; }
    public string To { get; init; }
    public string Subject { get; init; }
    public string? BodyHtml { get; init; }
    public string? BodyPlain { get; init; }
    public string? FromEmail { get; init; }
    public string? FromName { get; init; }
    public string Language { get; init; } = "ptBR";
    public EmailPriority Priority { get; init; } = EmailPriority.Normal;
    public bool BypassUnsubscribeCheck { get; init; }
    public IReadOnlyList<EmailAttachment>? Attachments { get; init; }
    public IReadOnlyDictionary<string, string>? Metadata { get; init; }

    public EmailMessage(EmailType type, string to, string subject)
    {
        Type = type;
        To = to ?? throw new ArgumentNullException(nameof(to));
        Subject = subject ?? throw new ArgumentNullException(nameof(subject));
    }
}
