using Trips.Domain.Primitives;

namespace Trips.Domain.Events.Trip.Event;

public sealed record EventUpdatedDomainEvent(Guid EventId, Guid TripId) : IDomainEvent;
