using Trips.Domain.Primitives;

namespace Trips.Domain.Events.Trip;

public sealed record TripUpdatedDomainEvent(Guid TripId) : IDomainEvent;
