using System.Diagnostics;
using MediatR;
using Shared.Observability;
using Trips.Application.Behaviors;

namespace Tests.Unit.Observability;

public class TelemetryBehaviorTests
{
    [Fact]
    public async Task Handle_ShouldCreateActivity_OnSuccess()
    {
        var activities = new List<Activity>();
        using var listener = new ActivityListener();
        listener.ShouldListenTo = source => source.Name == TelemetryConstants.ApplicationSourceName;
        listener.Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllData;
        listener.ActivityStarted = a => activities.Add(a);
        ActivitySource.AddActivityListener(listener);

        var behavior = new TelemetryBehavior<TestCommand, string>();
        RequestHandlerDelegate<string> next = ct => Task.FromResult("done");
        var result = await behavior.Handle(new TestCommand(), next, CancellationToken.None);

        Assert.Equal("done", result);
        var activity = Assert.Single(activities, a => a.DisplayName == "TestCommand");
        Assert.NotNull(activity);
        Assert.Equal("TestCommand", activity.DisplayName);
        Assert.Equal(typeof(TestCommand).FullName, activity.GetTagItem(TelemetryTags.RequestType));
        Assert.Equal("TestCommand", activity.GetTagItem(TelemetryTags.RequestName));
    }

    [Fact]
    public async Task Handle_ShouldSetErrorTags_OnException()
    {
        var activities = new List<Activity>();
        using var listener = new ActivityListener();
        listener.ShouldListenTo = source => source.Name == TelemetryConstants.ApplicationSourceName;
        listener.Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllData;
        listener.ActivityStarted = a => activities.Add(a);
        ActivitySource.AddActivityListener(listener);

        var behavior = new TelemetryBehavior<TestCommand, string>();
        RequestHandlerDelegate<string> next = ct => throw new InvalidOperationException("test error");

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            behavior.Handle(new TestCommand(), next, CancellationToken.None));

        Assert.Equal("test error", ex.Message);
        var activity = Assert.Single(activities, a => a.DisplayName == "TestCommand");
        Assert.NotNull(activity);
        Assert.Equal("InvalidOperationException", activity.GetTagItem("error.type"));
        Assert.Equal("test error", activity.GetTagItem("error.message"));
        Assert.Equal(ActivityStatusCode.Error, activity.Status);
    }

    public class TestCommand
    {
    }
}
