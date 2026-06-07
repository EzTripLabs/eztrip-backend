using Trips.Domain.Primitives;

namespace Trips.Domain.Events.Trip.Event;

public sealed record EventCreatedDomainEvent(Guid EventId, Guid TripId) : IDomainEvent;
