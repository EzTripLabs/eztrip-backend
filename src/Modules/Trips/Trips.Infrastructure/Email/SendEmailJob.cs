using Hangfire;
using Hangfire.Server;
using Microsoft.Extensions.Logging;
using Shared.Kernel.Email.Abstractions;
using Shared.Kernel.Email.Contracts;
using Shared.Kernel.Email.Models;

namespace Trips.Infrastructure.Email;

[AutomaticRetry(Attempts = 5, OnAttemptsExceeded = AttemptsExceededAction.Delete)]
public sealed class SendEmailJob
{
    private readonly IEmailSender sender;
    private readonly IEmailTrackingRepository tracking;
    private readonly ILogger<SendEmailJob> logger;

    public SendEmailJob(
        IEmailSender sender,
        IEmailTrackingRepository tracking,
        ILogger<SendEmailJob> logger)
    {
        this.sender = sender;
        this.tracking = tracking;
        this.logger = logger;
    }

    [Queue("emails")]
    public async Task ExecuteAsync(EmailMessage message, PerformContext? context, IJobCancellationToken cancellation)
    {
        var ct = cancellation.ShutdownToken;

        var exists = await tracking.ExistsAsync(message.MessageId, ct);
        if (exists)
        {
            logger.LogInformation("Email {MessageId} already processed, skipping", message.MessageId);
            return;
        }

        await tracking.InsertAsync(message, ct);

        var result = await sender.SendAsync(message, ct);

        if (result.Success)
        {
            await tracking.UpdateStatusAsync(
                message.MessageId, EmailTrackingStatus.Sent, cancellationToken: ct);
        }
        else
        {
            var retryCount = context?.GetJobParameter<int>("RetryCount") ?? 0;

            await tracking.UpdateStatusAsync(
                message.MessageId, EmailTrackingStatus.Failed,
                result.Error, retryCount, ct);

            if (!result.IsTransientError || retryCount >= 5)
            {
                await tracking.InsertDeadLetterAsync(message.MessageId,
                    result.Error ?? "Unknown error", ct);

                logger.LogError(
                    "Email {MessageId} failed permanently after {Retry} attempts: {Error}",
                    message.MessageId, retryCount, result.Error);

                return;
            }

            logger.LogWarning(
                "Email {MessageId} failed transiently (attempt {Retry}): {Error}",
                message.MessageId, retryCount + 1, result.Error);

            throw new InvalidOperationException(
                $"Email send failed (transient): {result.Error}");
        }
    }
}
