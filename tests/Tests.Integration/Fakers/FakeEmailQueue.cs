using Shared.Kernel.Email.Contracts;
using Shared.Kernel.Email.Models;

namespace Tests.Integration.Fakers;

public class FakeEmailQueue : IEmailQueue
{
    private readonly IEmailSender emailSender;

    public FakeEmailQueue(IEmailSender emailSender)
    {
        this.emailSender = emailSender;
    }

    public async Task EnqueueAsync(EmailMessage message, TimeSpan? delay = null, CancellationToken cancellationToken = default)
    {
        await emailSender.SendAsync(message, cancellationToken);
    }
}
