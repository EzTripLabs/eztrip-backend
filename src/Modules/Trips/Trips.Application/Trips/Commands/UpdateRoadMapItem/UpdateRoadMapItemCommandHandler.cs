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

		var roadMap = await UnitOfWork.RoadMapRepository.FindById(request.ItemId);
		if (roadMap is null)
			return "Road map item not found";

		if (request.Date.Date < trip.StartAt.Date || request.Date.Date > trip.EndAt.Date)
			return "The item date must be between the trip start and end dates";

		roadMap.Update(
			request.Date,
			request.Name,
			request.Address,
			request.Description,
			request.AvgCost
		);

		await UnitOfWork.RoadMapRepository.Update(roadMap);

		return Result<Guid>.Success(roadMap.Id);
	}
}
