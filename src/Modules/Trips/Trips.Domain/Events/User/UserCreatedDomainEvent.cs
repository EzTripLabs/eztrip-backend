using Trips.Domain.Primitives;

namespace Trips.Domain.Events.User;

public record UserCreatedDomainEvent(Guid Id) : IDomainEvent;
