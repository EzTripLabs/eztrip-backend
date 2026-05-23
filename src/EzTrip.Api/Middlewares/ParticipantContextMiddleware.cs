using System.Diagnostics;
using EzTrip.Api.Extensions;
using Shared.Observability;
using Trips.Domain.Repositories;

namespace EzTrip.Api.Middlewares;

public class ParticipantContextMiddleware : IMiddleware
{
	private readonly IUnitOfWork unitOfWork;

	public ParticipantContextMiddleware(IUnitOfWork unitOfWork)
	{
		this.unitOfWork = unitOfWork;
	}

	public async Task InvokeAsync(HttpContext context, RequestDelegate next)
	{
		var tripId = context.GetRouteValue("tripId") as string;

		if (tripId is null)
		{
			await next(context);
			return;
		}

		var userId = context.User.GetId();

		using (var activity = TelemetryActivitySources.Application.StartActivity(
			"Middleware: ParticipantContext", ActivityKind.Internal))
		{
			var participant = await unitOfWork.ParticipantRepository.FindByTripIdAndUserId(Guid.Parse(tripId), userId);

			if (activity is not null)
			{
				activity.SetTag(TelemetryTags.ParticipantTripId, tripId);
				activity.SetTag(TelemetryTags.ParticipantUserId, userId.ToString());
				activity.SetTag(TelemetryTags.ParticipantFound, participant is { Active: true });
			}

			if (participant is null or { Active: false })
			{
				await next(context);
				return;
			}

			var permissions = await unitOfWork.ParticipantRepository.FindPermissions(participant.TripId, participant.UserId);

			context.Items["ParticipantContext"] = new ParticipantContext(participant, permissions);
		}

		await next(context);
	}
}
