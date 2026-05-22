namespace Shared.Kernel.Email.Abstractions;

public interface IEmailUnsubscribeRepository
{
    public Task InsertUnsubscribeAsync(string email, string? reason = null, CancellationToken cancellationToken = default);
    public Task<bool> IsUnsubscribedAsync(string email, CancellationToken cancellationToken = default);
}
