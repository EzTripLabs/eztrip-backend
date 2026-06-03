using MediatR;
using Microsoft.Extensions.Logging;
using Shared.Kernel.Abstractions;
using Trips.Domain.Primitives;
using Trips.Domain.Repositories;

namespace Trips.Application.Abstractions;

public abstract class CommandHandler<TCommand, TResponse>
	: ICommandHandler<TCommand, Result<TResponse>>
	where TCommand : ICommand<Result<TResponse>>
{
	protected readonly ILogger Logger;
	protected readonly IUnitOfWork UnitOfWork;
	protected readonly IMediator Mediator;
	protected readonly List<IDomainEvent> DomainEvents = new();

	protected CommandHandler(ILogger logger, IUnitOfWork unitOfWork, IMediator mediator)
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
				try
				{
					await Mediator.Publish(domainEvent, cancellationToken).ConfigureAwait(false);
				}
				catch (Exception ex)
				{
					Logger.LogError(ex, "Failed to publish domain event {DomainEventType}", domainEvent.GetType().Name);
				}
			}
		}
	}

	public abstract Task<Result<TResponse>> Handle(TCommand request, CancellationToken cancellationToken);
}

public abstract class CommandHandler<TCommand>
	: ICommandHandler<TCommand, Result>
	where TCommand : ICommand<Result>
{
	protected readonly ILogger Logger;
	protected readonly IUnitOfWork UnitOfWork;
	protected readonly IMediator Mediator;
	protected readonly List<IDomainEvent> DomainEvents = new();

	protected CommandHandler(
		ILogger logger,
		IUnitOfWork unitOfWork,
		IMediator mediator)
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
				try
				{
					await Mediator.Publish(domainEvent, cancellationToken).ConfigureAwait(false);
				}
				catch (Exception ex)
				{
					Logger.LogError(ex, "Failed to publish domain event {DomainEventType}", domainEvent.GetType().Name);
				}
			}
		}
	}

	public abstract Task<Result> Handle(TCommand request, CancellationToken cancellationToken);
}
