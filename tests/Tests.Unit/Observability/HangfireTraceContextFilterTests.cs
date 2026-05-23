using System.Diagnostics;
using Hangfire;
using Hangfire.Client;
using Hangfire.Common;
using Hangfire.States;
using NSubstitute;
using Shared.Observability;
using Trips.Infrastructure.Observability.Hangfire;

namespace Tests.Unit.Observability;

public class HangfireTraceContextFilterTests
{
	private readonly HangfireTraceContextFilter _filter = new();

	[Fact]
	public void OnCreating_ShouldSetJobParameters_WhenActivityIsPresent()
	{
		var activity = new Activity("test").SetIdFormat(ActivityIdFormat.W3C).Start();
		var context = CreateCreatingContext();

		_filter.OnCreating(context);

		Assert.Equal(activity.Id, context.GetJobParameter<string>("trace.traceparent"));
		Assert.Equal(activity.TraceStateString, context.GetJobParameter<string>("trace.tracestate"));
		activity.Stop();
	}

	[Fact]
	public void OnCreating_ShouldNotSetParameters_WhenNoActivity()
	{
		var context = CreateCreatingContext();

		_filter.OnCreating(context);

		Assert.Null(context.GetJobParameter<string>("trace.traceparent"));
		Assert.Null(context.GetJobParameter<string>("trace.tracestate"));
	}

	private static CreatingContext CreateCreatingContext()
	{
		var storage = NSubstitute.Substitute.For<JobStorage>();
		var connection = NSubstitute.Substitute.For<Hangfire.Storage.IStorageConnection>();
		var job = Job.FromExpression(() => SampleJob());
		var backgroundJob = new BackgroundJob("job-1", job, DateTime.UtcNow);
		var state = NSubstitute.Substitute.For<IState>();
		state.Name.Returns("Enqueued");
		var createContext = new CreateContext(storage, connection, job, state);
		return new CreatingContext(createContext);
	}

	public static void SampleJob() { }
}
