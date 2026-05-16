using Hangfire;
using Hangfire.Server;
using Microsoft.Extensions.Logging;
using Shared.Kernel.Email.Abstractions;
using Shared.Kernel.Email.Configuration;
using Shared.Kernel.Email.Contracts;
using Shared.Kernel.Email.Models;

namespace Trips.Infrastructure.Email;

[AutomaticRetry(Attempts = 5, OnAttemptsExceeded = AttemptsExceededAction.Delete)]
public sealed class SendEmailJob
{
    private readonly IEmailSender sender;
    private readonly IEmailTrackingRepository tracking;
    private readonly IEmailUnsubscribeRepository unsubscribeRepo;
    private readonly EmailRetrySettings retrySettings;
    private readonly ILogger<SendEmailJob> logger;

    public SendEmailJob(
        IEmailSender sender,
        IEmailTrackingRepository tracking,
        IEmailUnsubscribeRepository unsubscribeRepo,
        EmailRetrySettings retrySettings,
        ILogger<SendEmailJob> logger)
    {
        this.sender = sender;
        this.tracking = tracking;
        this.unsubscribeRepo = unsubscribeRepo;
        this.retrySettings = retrySettings;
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

        if (!message.BypassUnsubscribeCheck)
        {
            var isUnsubscribed = await unsubscribeRepo.IsUnsubscribedAsync(message.To, ct);
            if (isUnsubscribed)
            {
                await tracking.UpdateStatusAsync(
                    message.MessageId, EmailTrackingStatus.Skipped,
                    "Recipient is unsubscribed", cancellationToken: ct);

                logger.LogInformation(
                    "Email {MessageId} skipped for {Email}: recipient is unsubscribed",
                    message.MessageId, message.To);

                return;
            }
        }

        var result = await sender.SendAsync(message, ct);

        if (result.Success)
        {
            await tracking.UpdateStatusAsync(
                message.MessageId, EmailTrackingStatus.Sent, cancellationToken: ct);
        }
        else
        {
            var retryCount = context?.GetJobParameter<int>("RetryCount") ?? 0;

            if (!result.IsTransientError)
            {
                await tracking.DeadLetterAsync(message.MessageId,
                    result.Error ?? "Unknown error", retryCount, ct);

                logger.LogError(
                    "Email {MessageId} failed permanently after {Retry} attempts: {Error}",
                    message.MessageId, retryCount, result.Error);

                return;
            }

            await tracking.UpdateStatusAsync(
                message.MessageId, EmailTrackingStatus.Failed,
                result.Error, retryCount, ct);

            if (retryCount >= retrySettings.MaxRetryAttempts)
            {
                if (retrySettings.DeadLetterAfterMaxRetries)
                {
                    await tracking.DeadLetterAsync(message.MessageId,
                        result.Error ?? "Max retries exceeded", retryCount, ct);

                    logger.LogError(
                        "Email {MessageId} reached max retries ({MaxRetry}) with error: {Error}",
                        message.MessageId, retrySettings.MaxRetryAttempts, result.Error);
                }
                else
                {
                    logger.LogWarning(
                        "Email {MessageId} reached max retries ({MaxRetry}), dead letter disabled: {Error}",
                        message.MessageId, retrySettings.MaxRetryAttempts, result.Error);
                }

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
