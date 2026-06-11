using MediatR;
using Microsoft.Extensions.Logging;
using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;
using Trips.Domain.Events.Trip.Event;
using Trips.Domain.Repositories;

namespace Trips.Application.Events.Commands.RemoveEventParticipant;

public class RemoveEventParticipantCommandHandler : CommandHandler<RemoveEventParticipantCommand, Guid>
{
	public RemoveEventParticipantCommandHandler(
		ILogger logger,
		IUnitOfWork unitOfWork,
		IMediator mediator) : base(logger, unitOfWork, mediator) { }

	public override async Task<Result<Guid>> Handle(
		RemoveEventParticipantCommand request,
		CancellationToken cancellationToken)
	{
		var ev = await UnitOfWork.EventRepository.FindById(request.EventId);
		if (ev is null || ev.TripId != request.TripId)
			return "Event not found";

		var canManage = request.RequesterCanManage || ev.CreatedBy == request.RequesterUserId;

		if (!canManage && request.UserId != request.RequesterUserId)
			return "You can only remove yourself from this event";

		var existingUserIds = await UnitOfWork.EventParticipantRepository.FindUserIdsByEventId(request.EventId);
		var wasParticipant = existingUserIds.Contains(request.UserId);

		await UnitOfWork.EventParticipantRepository.Delete(request.EventId, request.UserId);

		if (wasParticipant)
		{
			DomainEvents.Add(new EventUpdatedDomainEvent(request.EventId, request.TripId));
			await DispatchDomainEventsAsync(cancellationToken);
		}

		return Result<Guid>.Success(request.EventId);
	}
}
