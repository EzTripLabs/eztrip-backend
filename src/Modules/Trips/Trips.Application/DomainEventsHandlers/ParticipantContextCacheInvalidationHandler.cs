using Microsoft.Extensions.Logging;
using Trips.Domain.Events.Trip.Participant;
using Trips.Domain.Primitives;
using Trips.Domain.Repositories;

namespace Trips.Application.DomainEventsHandlers;

public sealed class ParticipantContextCacheInvalidationHandler :
	IDomainEventHandler<ParticipantPermissionsUpdatedDomainEvent>,
	IDomainEventHandler<ParticipantRemovedDomainEvent>
{
	private readonly ICacheRepository cache;
	private readonly ILogger<ParticipantContextCacheInvalidationHandler> logger;

	public ParticipantContextCacheInvalidationHandler(
		ICacheRepository cache,
		ILogger<ParticipantContextCacheInvalidationHandler> logger
	)
	{
		this.cache = cache;
		this.logger = logger;
	}

	public async Task Handle(ParticipantPermissionsUpdatedDomainEvent domainEvent, CancellationToken cancellationToken)
	{
		var cacheKey = CacheKey(domainEvent.TripId, domainEvent.UserId);
		await cache.RemoveAsync(cacheKey);
	}

	public async Task Handle(ParticipantRemovedDomainEvent domainEvent, CancellationToken cancellationToken)
	{
		var cacheKey = CacheKey(domainEvent.TripId, domainEvent.RemovedUserId);
		await cache.RemoveAsync(cacheKey);
	}

	private static string CacheKey(Guid tripId, Guid userId)
		=> $"participant-context:{tripId}:{userId}";
}
