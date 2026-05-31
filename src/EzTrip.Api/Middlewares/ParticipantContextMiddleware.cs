using System.Diagnostics;
using EzTrip.Api.Extensions;
using Shared.Observability;
using Trips.Domain.Repositories;
using Trips.Infrastructure.Caching;

namespace EzTrip.Api.Middlewares;

public class ParticipantContextMiddleware : IMiddleware
{
	private readonly IUnitOfWork unitOfWork;
	private readonly ICacheRepository cache;
	private readonly ILogger<ParticipantContextMiddleware> logger;

	private static readonly TimeSpan CacheTtl = TimeSpan.FromMinutes(5);

	public ParticipantContextMiddleware(
		IUnitOfWork unitOfWork,
		ICacheRepository cache,
		ILogger<ParticipantContextMiddleware> logger
	)
	{
		this.unitOfWork = unitOfWork;
		this.cache = cache;
		this.logger = logger;
	}

	public async Task InvokeAsync(HttpContext context, RequestDelegate next)
	{
		var tripId = context.GetRouteValue("tripId") as string;

		if (tripId is null)
		{
			await next(context);
			return;
		}

		var tripGuid = Guid.Parse(tripId);

		var userId = context.User.GetId();

		using (var activity = TelemetryActivitySources.Application.StartActivity(
			"Middleware: ParticipantContext",
			ActivityKind.Internal
		))
		{
			var participantContext = await LoadContext(tripGuid, userId, context);

			if (activity is not null)
			{
				activity.SetTag(TelemetryTags.ParticipantTripId, tripId);
				activity.SetTag(TelemetryTags.ParticipantUserId, userId.ToString());
				activity.SetTag(TelemetryTags.ParticipantFound, participantContext is not null);
			}

			context.Items["ParticipantContext"] = participantContext;
		}

		await next(context);
	}

	private async Task<ParticipantContext> LoadContext(Guid tripId, Guid userId, HttpContext context)
	{
		var cacheKey = $"participant-context:{tripId}:{userId}";

		var cached = await cache.GetAsync<ParticipantContextCacheDto>(cacheKey);

		if (cached is not null)
			return new ParticipantContext(cached);

		var participant = await unitOfWork.ParticipantRepository.FindByTripIdAndUserId(tripId, userId);

		if (participant is null or { Active: false })
			return null;

		var permissions = await unitOfWork.ParticipantRepository.FindPermissions(participant.TripId, participant.UserId);

		var dto = new ParticipantContextCacheDto(
			TripId: participant.TripId,
			UserId: participant.UserId,
			IsAdmin: participant.IsAdmin,
			Permissions: permissions
		);

		await cache.SetAsync(cacheKey, dto, CacheTtl);

		return new ParticipantContext(participant, permissions);
	}
}
