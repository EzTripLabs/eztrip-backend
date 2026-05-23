namespace Shared.Kernel.Email.Configuration;

public sealed class EmailOptions
{
    public SmtpSettings Smtp { get; init; } = new();
    public EmailRetrySettings Retry { get; init; } = new();
    public EmailTemplateSettings Templates { get; init; } = new();
    public EmailUnsubscribeSettings Unsubscribe { get; init; } = new();
}
