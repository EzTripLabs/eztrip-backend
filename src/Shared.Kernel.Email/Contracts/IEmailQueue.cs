using Shared.Kernel.Email.Models;

namespace Shared.Kernel.Email.Contracts;

public interface IEmailQueue
{
    Task EnqueueAsync(EmailMessage message, TimeSpan? delay = null, CancellationToken cancellationToken = default);
}
