using MediatR;
using Microsoft.Extensions.Logging;
using Trips.Application.Abstractions;
using Trips.Domain.Repositories;

namespace Trips.Application.Trips.Commands.UpdateEvent;

public class UpdateEventCommandHandler : CommandHandler<UpdateEventCommand, Guid>
{
	public UpdateEventCommandHandler(
		ILogger logger,
		IUnitOfWork unitOfWork,
		IMediator mediator) : base(logger, unitOfWork, mediator) { }

	public override async Task<Result<Guid>> Handle(
		UpdateEventCommand request,
		CancellationToken cancellationToken)
	{
		var trip = await UnitOfWork.TripRepository.FindById(request.TripId);
		if (trip is null)
			return "Trip not found";

		var ev = await UnitOfWork.EventRepository.FindById(request.ItemId);
		if (ev is null)
			return "Event not found";

		if (request.Date.Date < trip.StartAt.Date || request.Date.Date > trip.EndAt.Date)
			return "The item date must be between the trip start and end dates";

		ev.Update(
			request.Date,
			request.Name,
			request.Address,
			request.Description,
			request.AvgCost
		);

		await UnitOfWork.EventRepository.Update(ev);

		return Result<Guid>.Success(ev.Id);
	}
}
