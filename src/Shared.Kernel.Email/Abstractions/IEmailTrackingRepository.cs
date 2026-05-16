using Shared.Kernel.Email.Models;

namespace Shared.Kernel.Email.Abstractions;

public interface IEmailTrackingRepository
{
    Task InsertAsync(EmailMessage message, CancellationToken cancellationToken = default);
    Task UpdateStatusAsync(Guid messageId, EmailTrackingStatus status, string? error = null, int? retryCount = null, CancellationToken cancellationToken = default);
    Task InsertDeadLetterAsync(Guid messageId, string finalError, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(Guid messageId, CancellationToken cancellationToken = default);
}
