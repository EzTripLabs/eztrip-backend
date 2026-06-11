using Trips.Domain.Primitives;

namespace Trips.Domain.Events.Trip.Event;

public sealed record EventDeletedDomainEvent(Guid EventId, Guid TripId) : IDomainEvent;
