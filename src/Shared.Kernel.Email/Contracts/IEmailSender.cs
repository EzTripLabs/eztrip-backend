using Shared.Kernel.Email.Models;

namespace Shared.Kernel.Email.Contracts;

public interface IEmailSender
{
    Task<EmailSendResult> SendAsync(EmailMessage message, CancellationToken cancellationToken = default);
}
