using System.Diagnostics;
using Hangfire.Common;
using Hangfire.Server;
using Microsoft.Extensions.Logging;
using Shared.Observability;

namespace Trips.Infrastructure.Observability.Hangfire;

public class HangfireTelemetryFilter : JobFilterAttribute, IServerFilter
{
	private readonly ILogger<HangfireTelemetryFilter> logger;

	public HangfireTelemetryFilter(ILogger<HangfireTelemetryFilter> logger)
	{
		this.logger = logger;
	}

	public void OnPerforming(PerformingContext context)
	{
		var job = context.BackgroundJob.Job;

		var traceparent = context.GetJobParameter<string>("trace.traceparent");
		var tracestate = context.GetJobParameter<string>("trace.tracestate");

		ActivityContext parentContext = default;

		if (!string.IsNullOrEmpty(traceparent))
		{
			ActivityContext.TryParse(traceparent, tracestate, out parentContext);
		}

		var activity = TelemetryActivitySources.Hangfire.StartActivity(
			$"Hangfire Job: {job.Type.Name}",
			ActivityKind.Internal,
			parentContext);

		if (activity is not null)
		{
			activity.SetTag(TelemetryTags.JobId, context.BackgroundJob.Id);
			activity.SetTag(TelemetryTags.JobType, job.Type.FullName);
			activity.SetTag(TelemetryTags.JobMethod, job.Method.Name);
		}

		context.Items["TelemetryActivity"] = activity;

		logger.LogInformation(
			"Starting Hangfire job {JobType} ({JobId})",
			job.Type.Name,
			context.BackgroundJob.Id);
	}

	public void OnPerformed(PerformedContext context)
	{
		using var activity = context.Items["TelemetryActivity"] as Activity;
		context.Items.Remove("TelemetryActivity");

		var job = context.BackgroundJob.Job;
		var durationMs = activity?.Duration.TotalMilliseconds ?? 0;

		var tags = new KeyValuePair<string, object?>("job.type", job.Type.Name);

		if (context.Canceled)
		{
			activity?.SetTag(TelemetryTags.JobDuration, durationMs);
			activity?.SetStatus(ActivityStatusCode.Error, "Job was cancelled");


			logger.LogWarning(
				"Hangfire job {JobType} ({JobId}) was cancelled after {Duration}ms",
				job.Type.Name,
				context.BackgroundJob.Id,
				durationMs);
			return;
		}

		if (context.Exception is not null)
		{
			activity?.SetTag(TelemetryTags.JobDuration, durationMs);
			activity?.SetTag("error.type", context.Exception.GetType().Name);
			activity?.SetTag("error.message", context.Exception.Message);
			activity?.SetStatus(ActivityStatusCode.Error, context.Exception.Message);

			logger.LogError(
				context.Exception,
				"Hangfire job {JobType} ({JobId}) failed after {Duration}ms",
				job.Type.Name,
				context.BackgroundJob.Id,
				durationMs);
			return;
		}

		logger.LogInformation(
			"Finished Hangfire job {JobType} ({JobId}) in {Duration}ms",
			job.Type.Name,
			context.BackgroundJob.Id,
			durationMs);
	}
}
