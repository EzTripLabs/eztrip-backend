using MediatR;
using Microsoft.Extensions.Logging;
using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;
using Trips.Domain.Repositories;

namespace Trips.Application.Events.Commands.UpdateEvent;

public class UpdateEventCommandHandler : CommandHandler<UpdateEventCommand, Guid>
{
	public UpdateEventCommandHandler(
		ILogger logger,
		IUnitOfWork unitOfWork,
		IMediator mediator
	) : base(logger, unitOfWork, mediator) { }

	public override async Task<Result<Guid>> Handle(
		UpdateEventCommand request,
		CancellationToken cancellationToken
	)
	{
		var trip = await UnitOfWork.TripRepository.FindById(request.TripId);

		if (trip is null)
			return "Trip not found";

		var tripEvent = await UnitOfWork.EventRepository.FindById(request.EventId);

		if (tripEvent is null)
			return "Event not found";

		var requester = await UnitOfWork.ParticipantRepository
			.FindByTripIdAndUserId(request.TripId, request.RequesterUserId);

		if (requester is null || requester.Active is false)
			return "Participant not found";

		var canEdit = requester.IsAdmin || tripEvent.CreatedBy == request.RequesterUserId || request.RequesterCanManage;

		if (!canEdit)
			return "Only the event creator or a participant with event management permission can edit this event";

		if (request.StartAt.Date < trip.StartAt.Date || request.StartAt.Date > trip.EndAt.Date)
			return "The event date must be between the trip start and end dates";

		if (request.EndAt.HasValue && request.EndAt.Value < request.StartAt)
			request = request with { EndAt = request.EndAt.Value.AddDays(1) };

		var metadata = new Dictionary<string, string>()
		{
			["avgCost"] = request.AvgCost ?? string.Empty
		};

		tripEvent.Update(
			request.Name,
			request.Description,
			request.Address,
			request.StartAt,
			request.EndAt,
			metadata
		);

		await UnitOfWork.EventRepository.Update(tripEvent);

		return Result<Guid>.Success(tripEvent.Id);
	}
}
