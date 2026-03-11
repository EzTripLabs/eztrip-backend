using MediatR;
using Microsoft.Extensions.Logging;
using Trips.Application.Abstractions;
using Trips.Domain.Repositories;

namespace Trips.Application.Trips.Commands.UpdateRoadMapItem;

public class UpdateRoadMapItemCommandHandler : CommandHandler<UpdateRoadMapItemCommand, Guid>
{
	public UpdateRoadMapItemCommandHandler(
		ILogger logger,
		IUnitOfWork unitOfWork,
		IMediator mediator) : base(logger, unitOfWork, mediator) { }

	public override async Task<Result<Guid>> Handle(
		UpdateRoadMapItemCommand request,
		CancellationToken cancellationToken)
	{
		var trip = await UnitOfWork.TripRepository.FindById(request.TripId);
		if (trip is null)
			return "Trip not found";

		var item = await UnitOfWork.RoadMapItemRepository.FindById(request.ItemId);
		if (item is null)
			return "Road map item not found";

		if (request.Date.Date < trip.StartAt.Date || request.Date.Date > trip.EndAt.Date)
			return "A data do item deve estar entre o início e o fim da viagem";

		item.Update(
			request.Date,
			request.Name,
			request.ExpectedTime,
			request.Address,
			request.Description,
			request.AvgCost
		);

		await UnitOfWork.RoadMapItemRepository.Update(item);

		return Result<Guid>.Success(item.Id);
	}
}
