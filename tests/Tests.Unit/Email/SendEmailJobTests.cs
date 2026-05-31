using System.Diagnostics;
using Hangfire;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Shared.Kernel.Email.Abstractions;
using Shared.Observability;
using Shared.Kernel.Email.Configuration;
using Shared.Kernel.Email.Contracts;
using Shared.Kernel.Email.Models;
using Trips.Infrastructure.Email;

namespace Tests.Unit.Email;

public class SendEmailJobTests
{
	private readonly IEmailSender sender = Substitute.For<IEmailSender>();
	private readonly IEmailTrackingRepository tracking = Substitute.For<IEmailTrackingRepository>();
	private readonly IEmailUnsubscribeRepository unsubscribeRepo = Substitute.For<IEmailUnsubscribeRepository>();
	private readonly ILogger<SendEmailJob> logger = Substitute.For<ILogger<SendEmailJob>>();
	private readonly SendEmailJob job;

	private readonly EmailRetrySettings retrySettings = new()
	{
		MaxRetryAttempts = 5,
		RetryDelayBaseSeconds = 30,
		RetryDelayMultiplier = 2.0,
		MaxDelaySeconds = 3600,
		DeadLetterAfterMaxRetries = true
	};
	public SendEmailJobTests()
	{
		var emailOptions = new EmailOptions
		{
			Retry = retrySettings
		};

		job = new SendEmailJob(sender, tracking, unsubscribeRepo, emailOptions, logger);
	}

	[Fact]
	public async Task ExecuteAsync_ShouldSkip_WhenMessageAlreadyExists()
	{
		var message = new EmailMessage(EmailType.EmailVerification, "user@test.com", "Subject");
		tracking.ExistsAsync(message.MessageId, default).Returns(true);

		await job.ExecuteAsync(message, null, Substitute.For<IJobCancellationToken>());

		await sender.DidNotReceiveWithAnyArgs().SendAsync(default);
	}

	[Fact]
	public async Task ExecuteAsync_ShouldSendAndTrack_WhenSuccess()
	{
		var message = new EmailMessage(EmailType.EmailVerification, "user@test.com", "Subject");
		tracking.ExistsAsync(message.MessageId, default).Returns(false);
		sender.SendAsync(message, default).Returns(EmailSendResult.Ok(message.MessageId));

		await job.ExecuteAsync(message, null, Substitute.For<IJobCancellationToken>());

		await tracking.Received(1).InsertAsync(message, default);
		await sender.Received(1).SendAsync(message, default);
		await tracking.Received(1).UpdateStatusAsync(
			message.MessageId, EmailTrackingStatus.Sent,
			Arg.Is<string?>(s => s == null),
			Arg.Is<int?>(i => i == null),
			default);
	}

	[Fact]
	public async Task ExecuteAsync_ShouldUpdateFailed_WhenTransientError()
	{
		var message = new EmailMessage(EmailType.EmailVerification, "user@test.com", "Subject");
		tracking.ExistsAsync(message.MessageId, default).Returns(false);
		sender.SendAsync(message, default)
			.Returns(EmailSendResult.Fail(message.MessageId, "SMTP timeout", isTransient: true));

		var exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
			job.ExecuteAsync(message, null, Substitute.For<IJobCancellationToken>()));

		Assert.Contains("transient", exception.Message, StringComparison.OrdinalIgnoreCase);

		await tracking.Received(1).InsertAsync(message, default);
		await tracking.Received(1).UpdateStatusAsync(
			message.MessageId, EmailTrackingStatus.Failed,
			"SMTP timeout", 0, default);
	}

	[Fact]
	public async Task ExecuteAsync_ShouldDeadLetter_WhenPermanentError()
	{
		var message = new EmailMessage(EmailType.EmailVerification, "user@test.com", "Subject");
		tracking.ExistsAsync(message.MessageId, default).Returns(false);
		sender.SendAsync(message, default)
			.Returns(EmailSendResult.Fail(message.MessageId, "Invalid recipient", isTransient: false));

		await job.ExecuteAsync(message, null, Substitute.For<IJobCancellationToken>());

		await tracking.Received(1).DeadLetterAsync(
			message.MessageId, "Invalid recipient", default);
	}

	[Fact]
	public async Task ExecuteAsync_ShouldThrowTransient_WhenRetryCountIsDefault()
	{
		var message = new EmailMessage(EmailType.EmailVerification, "user@test.com", "Subject");
		tracking.ExistsAsync(message.MessageId, default).Returns(false);
		sender.SendAsync(message, default)
			.Returns(EmailSendResult.Fail(message.MessageId, "SMTP timeout", isTransient: true));

		var exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
			job.ExecuteAsync(message, null, Substitute.For<IJobCancellationToken>()));

		Assert.Contains("transient", exception.Message, StringComparison.OrdinalIgnoreCase);
		await tracking.Received(1).UpdateStatusAsync(
			message.MessageId, EmailTrackingStatus.Failed,
			"SMTP timeout", 0, default);
	}

	[Fact]
	public async Task ExecuteAsync_ShouldPropagateCancellationToken()
	{
		var message = new EmailMessage(EmailType.EmailVerification, "user@test.com", "Subject");
		tracking.ExistsAsync(message.MessageId, default).Returns(false);
		sender.SendAsync(message, Arg.Any<CancellationToken>()).Returns(EmailSendResult.Ok(message.MessageId));

		var cts = new CancellationTokenSource();
		var jobCancellationToken = Substitute.For<IJobCancellationToken>();
		jobCancellationToken.ShutdownToken.Returns(cts.Token);

		await job.ExecuteAsync(message, null, jobCancellationToken);

		await sender.Received(1).SendAsync(message, cts.Token);
	}

	[Fact]
	public async Task ExecuteAsync_ShouldPassDefaultRetryCount_WhenContextIsNull()
	{
		var message = new EmailMessage(EmailType.EmailVerification, "user@test.com", "Subject");
		tracking.ExistsAsync(message.MessageId, default).Returns(false);

		sender.SendAsync(message, default)
			.Returns(EmailSendResult.Fail(message.MessageId, "Timeout", isTransient: true));

		var exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
			job.ExecuteAsync(message, null, Substitute.For<IJobCancellationToken>()));

		await tracking.Received(1).UpdateStatusAsync(
			message.MessageId, EmailTrackingStatus.Failed,
			"Timeout", 0, default);
	}

	[Fact]
	public async Task ExecuteAsync_ShouldSkip_WhenRecipientIsUnsubscribed()
	{
		var message = new EmailMessage(EmailType.EmailVerification, "unsubscribed@test.com", "Subject");
		tracking.ExistsAsync(message.MessageId, default).Returns(false);
		unsubscribeRepo.IsUnsubscribedAsync("unsubscribed@test.com", default).Returns(true);

		await job.ExecuteAsync(message, null, Substitute.For<IJobCancellationToken>());

		await tracking.Received(1).InsertAsync(message, default);
		await tracking.Received(1).UpdateStatusAsync(
			message.MessageId, EmailTrackingStatus.Skipped,
			"Recipient is unsubscribed", null, default);
		await sender.DidNotReceiveWithAnyArgs().SendAsync(default);
	}

	[Fact]
	public async Task ExecuteAsync_ShouldNotCheckUnsubscribe_WhenBypassIsTrue()
	{
		var message = new EmailMessage(EmailType.PasswordReset, "unsubscribed@test.com", "Subject")
		{
			BypassUnsubscribeCheck = true
		};
		tracking.ExistsAsync(message.MessageId, default).Returns(false);
		sender.SendAsync(message, default).Returns(EmailSendResult.Ok(message.MessageId));

		await job.ExecuteAsync(message, null, Substitute.For<IJobCancellationToken>());

		await unsubscribeRepo.DidNotReceiveWithAnyArgs().IsUnsubscribedAsync(default);
		await sender.Received(1).SendAsync(message, default);
	}

	[Fact]
	public async Task ExecuteAsync_ShouldSendNormally_WhenRecipientIsNotUnsubscribed()
	{
		var message = new EmailMessage(EmailType.EmailVerification, "active@test.com", "Subject");
		tracking.ExistsAsync(message.MessageId, default).Returns(false);
		sender.SendAsync(message, default).Returns(EmailSendResult.Ok(message.MessageId));

		await job.ExecuteAsync(message, null, Substitute.For<IJobCancellationToken>());

		await sender.Received(1).SendAsync(message, default);
		await tracking.Received(1).UpdateStatusAsync(
			message.MessageId, EmailTrackingStatus.Sent,
			Arg.Is<string?>(s => s == null),
			Arg.Is<int?>(i => i == null),
			default);
	}

	[Fact]
	public async Task ExecuteAsync_ShouldCreateActivity_WhenSendingEmail()
	{
		var activities = new List<Activity>();
		using var listener = new ActivityListener();
		listener.ShouldListenTo = source => source.Name == TelemetryConstants.ApplicationSourceName;
		listener.Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllData;
		listener.ActivityStarted = a => activities.Add(a);
		ActivitySource.AddActivityListener(listener);

		var message = new EmailMessage(EmailType.EmailVerification, "user@test.com", "Subject");
		tracking.ExistsAsync(message.MessageId, default).Returns(false);
		sender.SendAsync(message, default).Returns(EmailSendResult.Ok(message.MessageId));

		await job.ExecuteAsync(message, null, Substitute.For<IJobCancellationToken>());

		var activity = Assert.Single(activities);
		Assert.NotNull(activity);
		Assert.Contains("Email", activity.DisplayName);
		Assert.Equal("EmailVerification", activity.GetTagItem(TelemetryTags.EmailType));
		Assert.Equal("user@test.com", activity.GetTagItem(TelemetryTags.EmailRecipient));
		Assert.Equal(message.MessageId, activity.GetTagItem(TelemetryTags.EmailMessageId));
		Assert.Equal(1, activity.GetTagItem(TelemetryTags.EmailAttempt));
	}

	[Fact]
	public async Task ExecuteAsync_ShouldSetErrorStatus_WhenEmailFails()
	{
		var activities = new List<Activity>();
		using var listener = new ActivityListener();
		listener.ShouldListenTo = source => source.Name == TelemetryConstants.ApplicationSourceName;
		listener.Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllData;
		listener.ActivityStarted = a => activities.Add(a);
		ActivitySource.AddActivityListener(listener);

		var message = new EmailMessage(EmailType.EmailVerification, "user@test.com", "Subject");
		tracking.ExistsAsync(message.MessageId, default).Returns(false);
		sender.SendAsync(message, default)
			.Returns(EmailSendResult.Fail(message.MessageId, "SMTP error", isTransient: false));

		await job.ExecuteAsync(message, null, Substitute.For<IJobCancellationToken>());

		var activity = Assert.Single(activities);
		Assert.NotNull(activity);
		Assert.Equal(ActivityStatusCode.Error, activity.Status);
	}
}
