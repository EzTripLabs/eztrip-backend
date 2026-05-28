using System.Diagnostics;
using MediatR;
using Shared.Observability;

namespace Trips.Application.Behaviors;

public class TelemetryBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : class
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;

        using var activity = TelemetryActivitySources.Application.StartActivity(
            requestName,
            ActivityKind.Internal);

        if (activity is not null)
        {
            activity.SetTag(TelemetryTags.RequestType, typeof(TRequest).FullName);
            activity.SetTag(TelemetryTags.RequestName, requestName);
        }

        try
        {
            var response = await next(cancellationToken).ConfigureAwait(false);

            return response;
        }
        catch (Exception ex)
        {
            if (activity is not null)
            {
                activity.SetTag("error.type", ex.GetType().Name);
                activity.SetTag("error.message", ex.Message);
                activity.SetStatus(ActivityStatusCode.Error, ex.GetType().Name);
            }

            throw;
        }
    }
}
