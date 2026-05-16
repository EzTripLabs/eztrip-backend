using System.Diagnostics;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using MimeKit;
using Shared.Kernel.Email.Configuration;
using Shared.Kernel.Email.Contracts;
using Shared.Kernel.Email.Models;

namespace Trips.Infrastructure.Email;

public sealed class MailKitEmailSender : IEmailSender
{
    private readonly SmtpSettings settings;
    private readonly SmtpConnectionPool pool;
    private readonly ILogger<MailKitEmailSender> logger;

    public MailKitEmailSender(
        SmtpSettings settings,
        SmtpConnectionPool pool,
        ILogger<MailKitEmailSender> logger)
    {
        this.settings = settings;
        this.pool = pool;
        this.logger = logger;
    }

    public async Task<EmailSendResult> SendAsync(EmailMessage message, CancellationToken ct = default)
    {
        try
        {
            var mimeMessage = await BuildMimeMessageAsync(message, ct);

            var client = await pool.AcquireAsync(ct);

            try
            {
                await client.SendAsync(mimeMessage, ct);
            }
            finally
            {
                await pool.ReleaseAsync(client);
            }

            logger.LogInformation(
                "Email sent: {MessageId} type={Type} to={To} subject={Subject}",
                message.MessageId, message.Type, message.To, message.Subject);

            return EmailSendResult.Ok(message.MessageId);
        }
        catch (Exception ex) when (IsTransient(ex))
        {
            logger.LogWarning(ex,
                "Transient error sending email {MessageId} to {To}: {Error}",
                message.MessageId, message.To, ex.Message);

            return EmailSendResult.Fail(message.MessageId, ex.Message, isTransient: true);
        }
        catch (Exception ex)
        {
            logger.LogError(ex,
                "Permanent error sending email {MessageId} to {To}: {Error}",
                message.MessageId, message.To, ex.Message);

            return EmailSendResult.Fail(message.MessageId, ex.Message, isTransient: false);
        }
    }

    private async Task<MimeMessage> BuildMimeMessageAsync(EmailMessage message, CancellationToken ct)
    {
        var mimeMessage = new MimeMessage();

        mimeMessage.From.Add(new MailboxAddress(
            message.FromName ?? settings.FromName,
            message.FromEmail ?? settings.FromEmail));

        mimeMessage.To.Add(MailboxAddress.Parse(message.To));
        mimeMessage.Subject = message.Subject;

        mimeMessage.MessageId = MimeKit.Utils.MimeUtils.GenerateMessageId();

        var bodyBuilder = new BodyBuilder();

        if (!string.IsNullOrWhiteSpace(message.BodyHtml))
        {
            bodyBuilder.HtmlBody = message.BodyHtml;
        }

        if (!string.IsNullOrWhiteSpace(message.BodyPlain))
        {
            bodyBuilder.TextBody = message.BodyPlain;
        }

        if (message.Attachments?.Count > 0)
        {
            foreach (var attachment in message.Attachments)
            {
                using var stream = new MemoryStream(attachment.Content);
                await bodyBuilder.Attachments.AddAsync(
                    attachment.FileName, stream,
                    ContentType.Parse(attachment.MediaType), ct);
            }
        }

        mimeMessage.Body = bodyBuilder.ToMessageBody();

        if (message.Metadata?.TryGetValue("unsubscribeUrl", out var unsubscribeUrl) == true)
        {
            mimeMessage.Headers.Add("List-Unsubscribe", $"<{unsubscribeUrl}>");
            mimeMessage.Headers.Add("List-Unsubscribe-Post", "List-Unsubscribe=One-Click");
        }

        return mimeMessage;
    }

    private static bool IsTransient(Exception ex) => ex switch
    {
        SmtpCommandException smtpEx when (int)smtpEx.StatusCode >= 500 => true,
        SmtpCommandException => false,
        TimeoutException => true,
        IOException => true,
        _ => false
    };
}
