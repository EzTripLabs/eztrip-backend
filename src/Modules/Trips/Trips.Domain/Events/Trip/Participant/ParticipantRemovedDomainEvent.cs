using Trips.Domain.Primitives;

namespace Trips.Domain.Events.Trip.Participant;

public sealed record ParticipantRemovedDomainEvent(
	Guid TripId,
	Guid RemovedUserId,
	Guid RemovedByUserId
) : IDomainEvent;
