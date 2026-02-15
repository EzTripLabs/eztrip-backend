using Trips.Domain.Primitives;

namespace Trips.Domain.Events.Trip.Invitation.AccessRequest;

public record AccessRequestRejectedDomainEvent(
	Guid Id,
	Guid TripId,
	Guid RequesterId,
	Guid ReviewerId
) : IDomainEvent;
