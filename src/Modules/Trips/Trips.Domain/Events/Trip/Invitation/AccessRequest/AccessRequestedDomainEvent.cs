using Trips.Domain.Primitives;

namespace Trips.Domain.Events.Trip.Invitation.AccessRequest;

public record AccessRequestedDomainEvent(
	Guid Id,
	Guid TripId,
	Guid RequesterId
) : IDomainEvent;
