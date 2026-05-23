using System.Diagnostics;
using Hangfire;
using Hangfire.Common;
using Hangfire.Server;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Shared.Observability;
using Trips.Infrastructure.Observability.Hangfire;

namespace Tests.Unit.Observability;

internal static class HangfireJobHelper
{
    public static void SampleJob() { }
}

public class HangfireTelemetryFilterTests
{
    private static readonly Job TestJob = Job.FromExpression(() => HangfireJobHelper.SampleJob());
    private static readonly BackgroundJob TestBackgroundJob = new("job-1", TestJob, DateTime.UtcNow);

    private readonly ILogger<HangfireTelemetryFilter> _logger = Substitute.For<ILogger<HangfireTelemetryFilter>>();
    private readonly HangfireTelemetryFilter _filter;

    public HangfireTelemetryFilterTests()
    {
        _filter = new HangfireTelemetryFilter(_logger);
    }

    [Fact]
    public void OnPerforming_ShouldCreateActivity_WithTags()
    {
        var activities = new List<Activity>();
        using var listener = new ActivityListener();
        listener.ShouldListenTo = source => source.Name == TelemetryConstants.HangfireSourceName;
        listener.Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllData;
        listener.ActivityStarted = a => activities.Add(a);
        ActivitySource.AddActivityListener(listener);

        var context = CreatePerformingContext();
        _filter.OnPerforming(context);

        var activity = Assert.Single(activities, a => a.DisplayName.Contains("HangfireJobHelper"));
        Assert.NotNull(activity);
        Assert.Contains("HangfireJobHelper", activity.DisplayName);
        Assert.Equal("job-1", activity.GetTagItem(TelemetryTags.JobId));
        Assert.Contains("HangfireJobHelper", (string?)activity.GetTagItem(TelemetryTags.JobType));
        Assert.Equal("SampleJob", activity.GetTagItem(TelemetryTags.JobMethod));
        Assert.True(context.Items.ContainsKey("TelemetryActivity"));
    }

    [Fact]
    public void OnPerforming_OnPerformed_ShouldRecordCompletion()
    {
        using var listener = new ActivityListener();
        listener.ShouldListenTo = source => source.Name == TelemetryConstants.HangfireSourceName;
        listener.Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllData;
        ActivitySource.AddActivityListener(listener);

        var performingContext = CreatePerformingContext();
        _filter.OnPerforming(performingContext);

        var performedContext = new PerformedContext(performingContext, null, false, null);
        _filter.OnPerformed(performedContext);

        Assert.DoesNotContain("TelemetryActivity", performingContext.Items);
    }

    [Fact]
    public void OnPerformed_ShouldRecordError_WhenExceptionOccurs()
    {
        using var listener = new ActivityListener();
        listener.ShouldListenTo = source => source.Name == TelemetryConstants.HangfireSourceName;
        listener.Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllData;
        ActivitySource.AddActivityListener(listener);

        var activities = new List<Activity>();
        listener.ActivityStarted = a => activities.Add(a);

        var performingContext = CreatePerformingContext();
        _filter.OnPerforming(performingContext);

        var performedContext = new PerformedContext(
            performingContext, null, false, new InvalidOperationException("job failed"));
        _filter.OnPerformed(performedContext);

        var activity = Assert.Single(activities);
        Assert.NotNull(activity);
        Assert.Equal(ActivityStatusCode.Error, activity.Status);
        Assert.Equal("job failed", activity.StatusDescription);
        Assert.Equal("InvalidOperationException", activity.GetTagItem("error.type"));
        Assert.Equal("job failed", activity.GetTagItem("error.message"));
    }

    [Fact]
    public void OnPerformed_ShouldRecordCancelled_WhenJobIsCancelled()
    {
        using var listener = new ActivityListener();
        listener.ShouldListenTo = source => source.Name == TelemetryConstants.HangfireSourceName;
        listener.Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllData;
        ActivitySource.AddActivityListener(listener);

        var activities = new List<Activity>();
        listener.ActivityStarted = a => activities.Add(a);

        var performingContext = CreatePerformingContext();
        _filter.OnPerforming(performingContext);

        var performedContext = new PerformedContext(performingContext, null, true, null);
        _filter.OnPerformed(performedContext);

        var activity = Assert.Single(activities);
        Assert.NotNull(activity);
        Assert.Equal(ActivityStatusCode.Error, activity.Status);
        Assert.Equal("Job was cancelled", activity.StatusDescription);
    }



    private static PerformingContext CreatePerformingContext()
    {
        var connection = NSubstitute.Substitute.For<Hangfire.Storage.IStorageConnection>();
        var performContext = new PerformContext(connection, TestBackgroundJob, new JobCancellationToken(false));
        return new PerformingContext(performContext);
    }
}
