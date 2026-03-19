using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using MimeKit;
using Shared.Kernel.Contracts.Email;
using Shared.Kernel.Settings;

namespace Trips.Infrastructure.Email;

public sealed class MailKitEmailSender : IEmailSender
{
	private readonly SmtpSettings smtpSettings;
	private readonly ILogger<MailKitEmailSender> logger;

	public MailKitEmailSender(AppSettings appSettings, ILogger<MailKitEmailSender> logger)
	{
		this.logger = logger;

		smtpSettings = appSettings.SmtpSettings;
	}

	public async Task SendAsync(EmailMessage message, CancellationToken cancellationToken = default)
	{
		Validate();

		var mimeMessage = new MimeMessage();
		mimeMessage.From.Add(new MailboxAddress(smtpSettings.FromName, smtpSettings.FromEmail));
		mimeMessage.To.Add(MailboxAddress.Parse(message.To));
		mimeMessage.Subject = message.Subject;
		mimeMessage.Body = new TextPart("plain")
		{
			Text = message.Body
		};

		using (var client = new SmtpClient())
		{
			await client.ConnectAsync(
				smtpSettings.Host,
				smtpSettings.Port,
				smtpSettings.UseSsl ? SecureSocketOptions.SslOnConnect : SecureSocketOptions.None,
				cancellationToken
			);

			if (!string.IsNullOrWhiteSpace(smtpSettings.Username))
			{
				await client.AuthenticateAsync(
					smtpSettings.Username,
					smtpSettings.Password,
					cancellationToken
				);
			}

			await client.SendAsync(mimeMessage, cancellationToken);
			await client.DisconnectAsync(true, cancellationToken);
		}

		logger.LogInformation("Auth email sent to {To} with subject {Subject}", message.To, message.Subject);
	}

	public void Validate()
	{
		if (string.IsNullOrWhiteSpace(smtpSettings.Host))
			throw new InvalidOperationException("SMTP host must be configured.");

		if (smtpSettings.Port <= 0)
			throw new InvalidOperationException("SMTP port must be greater than zero.");

		if (string.IsNullOrWhiteSpace(smtpSettings.FromEmail))
			throw new InvalidOperationException("SMTP from email must be configured.");
	}
}
