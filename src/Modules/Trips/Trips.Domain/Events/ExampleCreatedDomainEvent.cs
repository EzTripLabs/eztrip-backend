using Trips.Domain.Primitives;

namespace Trips.Domain.Events;

public record ExampleCreatedDomainEvent(Guid Id) : IDomainEvent;
