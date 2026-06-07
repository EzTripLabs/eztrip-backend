using MediatR;
using Microsoft.Extensions.Logging;
using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;
using Trips.Domain.Events.Trip.Event;
using Trips.Domain.Repositories;

namespace Trips.Application.Events.Commands.DeleteEvent;

public class DeleteEventCommandHandler : CommandHandler<DeleteEventCommand, Guid>
{
	public DeleteEventCommandHandler(
		ILogger logger,
		IUnitOfWork unitOfWork,
		IMediator mediator
	) : base(logger, unitOfWork, mediator) { }

	public override async Task<Result<Guid>> Handle(
		DeleteEventCommand request,
		CancellationToken cancellationToken
	)
	{
		var trip = await UnitOfWork.TripRepository.FindById(request.TripId);
		if (trip is null)
			return "Trip not found";

		var tripEvent = await UnitOfWork.EventRepository.FindById(request.EventId);
		if (tripEvent is null || tripEvent.TripId != request.TripId)
			return "Event not found";

		var requester = await UnitOfWork.ParticipantRepository
			.FindByTripIdAndUserId(request.TripId, request.RequesterUserId);

		if (requester is null || requester.Active is false)
			return "Participant not found";

		var canDelete = requester.IsAdmin || tripEvent.CreatedBy == request.RequesterUserId;

		if (!canDelete)
			return "Only the owner or an admin can delete this event";

		await UnitOfWork.EventRepository.Delete(request.EventId);

		DomainEvents.Add(new EventDeletedDomainEvent(request.EventId, request.TripId));
		await DispatchDomainEventsAsync(cancellationToken);

		return Result<Guid>.Success(request.EventId);
	}
}
