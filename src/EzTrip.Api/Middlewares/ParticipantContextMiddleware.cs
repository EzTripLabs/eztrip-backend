using EzTrip.Api.Extensions;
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

		var participant = await unitOfWork.ParticipantRepository.FindByTripIdAndUserId(Guid.Parse(tripId), userId);

		if (participant is null or { Active: false })
		{
			await next(context);
			return;
		}

		var permissions = await unitOfWork.ParticipantRepository.FindPermissions(participant.TripId, participant.UserId);

		context.Items["ParticipantContext"] = new ParticipantContext(participant, permissions);

		await next(context);
	}
}
