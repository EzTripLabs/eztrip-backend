using MediatR;
using Microsoft.Extensions.Logging;
using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;
using Trips.Domain.Events.Trip.Event;
using Trips.Domain.Repositories;

namespace Trips.Application.Events.Commands.AddEventParticipants;

public class AddEventParticipantsCommandHandler : CommandHandler<AddEventParticipantsCommand, Guid>
{
	public AddEventParticipantsCommandHandler(
		ILogger logger,
		IUnitOfWork unitOfWork,
		IMediator mediator) : base(logger, unitOfWork, mediator) { }

	public override async Task<Result<Guid>> Handle(
		AddEventParticipantsCommand request,
		CancellationToken cancellationToken)
	{
		var ev = await UnitOfWork.EventRepository.FindById(request.EventId);
		if (ev is null || ev.TripId != request.TripId)
			return "Event not found";

		var canManage = request.RequesterCanManage || ev.CreatedBy == request.RequesterUserId;

		if (!canManage)
		{
			if (request.UserIds.Count != 1 || request.UserIds[0] != request.RequesterUserId)
				return "You can only add yourself to this event";
		}

		var existingUserIds = await UnitOfWork.EventParticipantRepository.FindUserIdsByEventId(request.EventId);
		var existingSet = existingUserIds.ToHashSet();

		var newUserIds = request.UserIds.Where(id => !existingSet.Contains(id)).ToList();

		foreach (var userId in newUserIds)
		{
			var isParticipant = await UnitOfWork.ParticipantRepository.IsParticipant(request.TripId, userId);
			if (!isParticipant)
				return $"User {userId} is not a participant of this trip";
		}

		if (newUserIds.Count > 0)
		{
			await UnitOfWork.EventParticipantRepository.BulkInsert(request.EventId, newUserIds);

			DomainEvents.Add(new EventUpdatedDomainEvent(request.EventId, request.TripId));
			await DispatchDomainEventsAsync(cancellationToken);
		}

		return Result<Guid>.Success(request.EventId);
	}
}
