using Hangfire;
using Shared.Kernel.Email.Contracts;
using Shared.Kernel.Email.Models;

namespace Trips.Infrastructure.Email;

public sealed class HangfireEmailQueue : IEmailQueue
{
    private readonly IBackgroundJobClient jobClient;

    public HangfireEmailQueue(IBackgroundJobClient jobClient)
    {
        this.jobClient = jobClient;
    }

    public Task EnqueueAsync(EmailMessage message, TimeSpan? delay = null, CancellationToken ct = default)
    {
        if (delay.HasValue && delay.Value > TimeSpan.Zero)
        {
            jobClient.Schedule<SendEmailJob>(
                job => job.ExecuteAsync(message, null, JobCancellationToken.Null),
                delay.Value);
        }
        else
        {
            jobClient.Enqueue<SendEmailJob>(
                job => job.ExecuteAsync(message, null, JobCancellationToken.Null));
        }

        return Task.CompletedTask;
    }
}
