using MediatR;
using Microsoft.Extensions.Logging;
using Trips.Domain.Primitives;
using Trips.Domain.Repositories;

namespace Trips.Application.Abstractions;

public abstract class DomainEventsHandler<TDomainEvent> : IDomainEventHandler<TDomainEvent>
	where TDomainEvent : IDomainEvent
{
	protected readonly ILogger Logger;
	protected readonly IUnitOfWork UnitOfWork;
	protected readonly IMediator Mediator;
	protected readonly List<IDomainEvent> DomainEvents = new();

	protected DomainEventsHandler(
		ILogger logger,
		IUnitOfWork unitOfWork,
		IMediator mediator
	)
	{
		Logger = logger;
		UnitOfWork = unitOfWork;
		Mediator = mediator;
	}

	protected async Task DispatchDomainEventsAsync(CancellationToken cancellationToken)
	{
		if (DomainEvents.Count > 0)
		{
			foreach (var domainEvent in DomainEvents)
			{
				await Mediator.Publish(domainEvent, cancellationToken).ConfigureAwait(false);
			}
		}
	}

	public abstract Task Handle(TDomainEvent domainEvent, CancellationToken cancellationToken);
}
