using Shared.Kernel.Email.Configuration;

namespace Shared.Kernel.Email;

public sealed class EmailOptions
{
    public SmtpSettings Smtp { get; init; } = new();
    public EmailRetrySettings Retry { get; init; } = new();
    public EmailTemplateSettings Templates { get; init; } = new();
}
