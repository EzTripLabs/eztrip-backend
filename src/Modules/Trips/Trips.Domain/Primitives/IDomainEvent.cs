using MediatR;

namespace Trips.Domain.Primitives;

public interface IDomainEvent : INotification;

public interface IDomainEventHandler<TDomainEvent> : INotificationHandler<TDomainEvent>
	where TDomainEvent : IDomainEvent
{
	public new Task Handle(TDomainEvent domainEvent, CancellationToken cancellationToken);
}
