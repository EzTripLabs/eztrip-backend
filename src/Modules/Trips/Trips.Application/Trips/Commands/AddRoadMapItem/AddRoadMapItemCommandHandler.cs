using MediatR;
using Microsoft.Extensions.Logging;
using Trips.Application.Abstractions;
using Trips.Domain.Entities.Trip.RoadMap;
using Trips.Domain.Repositories;
using RoadMap = Trips.Domain.Entities.Trip.RoadMap.RoadMap;

namespace Trips.Application.Trips.Commands.AddRoadMapItem;

public class AddRoadMapItemCommandHandler : CommandHandler<AddRoadMapItemCommand, Guid>
{
	public AddRoadMapItemCommandHandler(
		ILogger logger,
		IUnitOfWork unitOfWork,
		IMediator mediator) : base(logger, unitOfWork, mediator) { }

	public override async Task<Result<Guid>> Handle(
		AddRoadMapItemCommand request,
		CancellationToken cancellationToken)
	{
		var trip = await UnitOfWork.TripRepository.FindById(request.TripId);
		if (trip is null)
			return "Trip not found";

		if (request.Date.Date < trip.StartAt.Date || request.Date.Date > trip.EndAt.Date)
			return "A data do item deve estar entre o início e o fim da viagem";

		var roadMap = await UnitOfWork.RoadMapRepository.FindByTripId(request.TripId);
		if (roadMap is null)
		{
			roadMap = RoadMap.Create(request.TripId);
			await UnitOfWork.RoadMapRepository.Insert(roadMap);
		}

		var item = RoadMapItem.Create(
			roadMap.Id,
			request.Date,
			request.Name,
			request.ExpectedTime,
			request.Address,
			request.Description,
			request.AvgCost
		);

		await UnitOfWork.RoadMapItemRepository.Insert(item);

		return Result<Guid>.Success(item.Id);
	}
}
