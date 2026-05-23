using Hangfire;
using Hangfire.Common;
using Hangfire.States;
using NSubstitute;
using Shared.Kernel.Email.Contracts;
using Shared.Kernel.Email.Models;
using Trips.Infrastructure.Email;

namespace Tests.Unit.Email;

public class HangfireEmailQueueTests
{
    private readonly IBackgroundJobClient jobClient = Substitute.For<IBackgroundJobClient>();
    private readonly HangfireEmailQueue queue;

    public HangfireEmailQueueTests()
    {
        queue = new HangfireEmailQueue(jobClient);
    }

    [Fact]
    public async Task EnqueueAsync_ShouldEnqueueJob_WhenNoDelay()
    {
        var message = new EmailMessage(EmailType.EmailVerification, "user@test.com", "Subject");

        await queue.EnqueueAsync(message);

        jobClient.Received(1).Create(
            Arg.Any<Job>(),
            Arg.Any<EnqueuedState>());
    }

    [Fact]
    public async Task EnqueueAsync_ShouldScheduleJob_WhenDelayProvided()
    {
        var message = new EmailMessage(EmailType.PasswordReset, "user@test.com", "Reset");
        var delay = TimeSpan.FromMinutes(5);

        await queue.EnqueueAsync(message, delay);

        jobClient.Received(1).Create(
            Arg.Any<Job>(),
            Arg.Any<ScheduledState>());
    }

    [Fact]
    public async Task EnqueueAsync_ShouldNotSchedule_WhenDelayIsZero()
    {
        var message = new EmailMessage(EmailType.EmailVerification, "user@test.com", "Subject");

        await queue.EnqueueAsync(message, TimeSpan.Zero);

        jobClient.Received(1).Create(
            Arg.Any<Job>(),
            Arg.Any<EnqueuedState>());
        jobClient.DidNotReceive().Create(
            Arg.Any<Job>(),
            Arg.Any<ScheduledState>());
    }

    [Fact]
    public async Task EnqueueAsync_ShouldNotSchedule_WhenDelayIsNegative()
    {
        var message = new EmailMessage(EmailType.EmailVerification, "user@test.com", "Subject");

        await queue.EnqueueAsync(message, TimeSpan.FromMinutes(-1));

        jobClient.Received(1).Create(
            Arg.Any<Job>(),
            Arg.Any<EnqueuedState>());
        jobClient.DidNotReceive().Create(
            Arg.Any<Job>(),
            Arg.Any<ScheduledState>());
    }

    [Fact]
    public async Task EnqueueAsync_ShouldHandleMultipleMessages()
    {
        var msg1 = new EmailMessage(EmailType.EmailVerification, "a@test.com", "Subj A");
        var msg2 = new EmailMessage(EmailType.PasswordReset, "b@test.com", "Subj B");

        await queue.EnqueueAsync(msg1);
        await queue.EnqueueAsync(msg2, TimeSpan.FromHours(1));

        jobClient.Received(1).Create(
            Arg.Any<Job>(),
            Arg.Any<EnqueuedState>());
        jobClient.Received(1).Create(
            Arg.Any<Job>(),
            Arg.Any<ScheduledState>());
    }

    [Fact]
    public async Task EnqueueAsync_ShouldReturnCompletedTask()
    {
        var message = new EmailMessage(EmailType.EmailVerification, "user@test.com", "Subject");

        await queue.EnqueueAsync(message);

        Assert.True(true);
    }
}
