using Shared.Kernel.Email.Models;

namespace Shared.Kernel.Email.Abstractions;

public interface IEmailTrackingRepository
{
    public Task InsertAsync(EmailMessage message, CancellationToken cancellationToken = default);
    public Task UpdateStatusAsync(Guid messageId, EmailTrackingStatus status, string? error = null, int? retryCount = null, CancellationToken cancellationToken = default);
    public Task DeadLetterAsync(Guid messageId, string finalError, int retryCount, CancellationToken cancellationToken = default);
    public Task<bool> ExistsAsync(Guid messageId, CancellationToken cancellationToken = default);
}
