using Shared.Kernel.Contracts.Email;

namespace Tests.Integration.Abstractions;

public class FakeEmailSender : IEmailSender
{
	private readonly List<EmailMessage> sentMessages = [];

	public IReadOnlyList<EmailMessage> SentMessages => sentMessages;

	public Task SendAsync(EmailMessage message, CancellationToken cancellationToken = default)
	{
		sentMessages.Add(message);
		return Task.CompletedTask;
	}

	public void Clear() => sentMessages.Clear();
}
