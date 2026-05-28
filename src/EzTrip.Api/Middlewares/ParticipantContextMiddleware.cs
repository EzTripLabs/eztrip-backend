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

		var userId = context.User.GetId();
		var tripGuid = Guid.Parse(tripId);
		var cacheKey = $"participant-context:{tripId}:{userId}";

		using (var activity = TelemetryActivitySources.Application.StartActivity(
			"Middleware: ParticipantContext",
			ActivityKind.Internal
		))
		{
			var cached = await cache.GetAsync<ParticipantContextCacheDto>(cacheKey);

			if (cached is not null)
			{
				context.Items["ParticipantContext"] = new ParticipantContext(cached);
				await next(context);
				return;
			}

			var participant = await unitOfWork.ParticipantRepository.FindByTripIdAndUserId(tripGuid, userId);

			if (participant is null or { Active: false })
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

			var permissions = await unitOfWork.ParticipantRepository.FindPermissions(participant.TripId, participant.UserId);

			var dto = new ParticipantContextCacheDto(
				TripId: participant.TripId,
				UserId: participant.UserId,
				IsAdmin: participant.IsAdmin,
				Permissions: permissions
			);

			await cache.SetAsync(cacheKey, dto, CacheTtl);

			context.Items["ParticipantContext"] = new ParticipantContext(participant, permissions);
		}

		await next(context);
	}
}
