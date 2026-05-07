using Trips.Domain.Primitives;

namespace Trips.Domain.Events.Trip;

public sealed record TripDeletedDomainEvent(Guid TripId, Guid DeletedByUserId, string TripName) : IDomainEvent;
