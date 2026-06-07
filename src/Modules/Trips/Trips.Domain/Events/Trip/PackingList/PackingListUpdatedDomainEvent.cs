using Trips.Domain.Primitives;

namespace Trips.Domain.Events.Trip.PackingList;

public sealed record PackingListUpdatedDomainEvent(
	Guid TripId,
	Guid UserId,
	int AppliedVersion
) : IDomainEvent;
