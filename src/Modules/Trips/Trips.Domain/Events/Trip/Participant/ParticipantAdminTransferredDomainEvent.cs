using Trips.Domain.Primitives;

namespace Trips.Domain.Events.Trip.Participant;

public sealed record ParticipantAdminTransferredDomainEvent(
	Guid TripId,
	Guid PreviousAdminId,
	Guid NewAdminId
) : IDomainEvent;
