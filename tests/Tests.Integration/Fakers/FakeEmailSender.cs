using Shared.Kernel.Email.Contracts;
using Shared.Kernel.Email.Models;

namespace Tests.Integration.Fakers;

public class FakeEmailSender : IEmailSender
{
	private readonly List<EmailMessage> sentMessages = [];

	public IReadOnlyList<EmailMessage> SentMessages => sentMessages;

	public Task<EmailSendResult> SendAsync(EmailMessage message, CancellationToken cancellationToken = default)
	{
		sentMessages.Add(message);
		return Task.FromResult(EmailSendResult.Ok(message.MessageId));
	}

	public void Clear() => sentMessages.Clear();
}
