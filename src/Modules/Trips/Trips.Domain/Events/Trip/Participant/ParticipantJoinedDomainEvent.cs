using Trips.Domain.Primitives;

namespace Trips.Domain.Events.Trip.Participant;

public record ParticipantJoinedDomainEvent(Guid TripId, Guid UserId) : IDomainEvent;
