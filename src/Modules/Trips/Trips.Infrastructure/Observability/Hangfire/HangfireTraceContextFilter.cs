using System.Diagnostics;
using Hangfire.Client;
using Hangfire.Common;

namespace Trips.Infrastructure.Observability.Hangfire;

public class HangfireTraceContextFilter : JobFilterAttribute, IClientFilter
{
    public void OnCreating(CreatingContext context)
    {
        var activity = Activity.Current;
        if (activity is not null && activity.IdFormat == ActivityIdFormat.W3C)
        {
            context.SetJobParameter("trace.traceparent", activity.Id);
            context.SetJobParameter("trace.tracestate", activity.TraceStateString);
        }
    }

    public void OnCreated(CreatedContext context)
    {
    }
}
