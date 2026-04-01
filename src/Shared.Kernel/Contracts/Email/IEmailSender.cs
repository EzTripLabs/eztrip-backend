namespace Shared.Kernel.Contracts.Email;

public interface IEmailSender
{
	public Task SendAsync(EmailMessage message, CancellationToken cancellationToken = default);
}
