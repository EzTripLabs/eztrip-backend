using Trips.Domain.Primitives;

namespace Trips.Domain.Events.User;

public sealed record AccountDeletedDomainEvent(Guid UserId) : IDomainEvent;
