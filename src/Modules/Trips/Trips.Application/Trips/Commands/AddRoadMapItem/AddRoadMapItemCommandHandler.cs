using MediatR;
using Microsoft.Extensions.Logging;
using Trips.Application.Abstractions;
using Trips.Domain.Entities.Trip.RoadMap;
using Trips.Domain.Repositories;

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
			return "The item date must be between the trip start and end dates";

		var roadMap = RoadMap.Create(
			request.TripId,
			request.Date,
			request.Name,
			request.Address,
			request.Description,
			request.AvgCost
		);

		await UnitOfWork.RoadMapRepository.Insert(roadMap);

		return Result<Guid>.Success(roadMap.Id);
	}
}
