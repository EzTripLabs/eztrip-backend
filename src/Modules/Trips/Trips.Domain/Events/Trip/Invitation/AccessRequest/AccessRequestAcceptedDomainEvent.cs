using Trips.Domain.Primitives;

namespace Trips.Domain.Events.Trip.Invitation.AccessRequest;

public record AccessRequestAcceptedDomainEvent(
	Guid Id,
	Guid TripId,
	Guid RequesterId,
	Guid ReviewerId
) : IDomainEvent;
