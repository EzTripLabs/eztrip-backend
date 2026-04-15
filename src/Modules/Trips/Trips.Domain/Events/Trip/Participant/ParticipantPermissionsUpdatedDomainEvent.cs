using Trips.Domain.Primitives;
using Trips.Domain.ValueObjects;

namespace Trips.Domain.Events.Trip.Participant;

public sealed record ParticipantPermissionsUpdatedDomainEvent(
	Guid TripId,
	Guid UserId,
	IEnumerable<Permission> Permissions
) : IDomainEvent;
