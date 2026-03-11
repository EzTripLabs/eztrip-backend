using MediatR;
using Microsoft.Extensions.Logging;
using Trips.Application.Abstractions;
using Trips.Domain.Repositories;

namespace Trips.Application.Trips.Commands.DeleteRoadMapItem;

public class DeleteRoadMapItemCommandHandler : CommandHandler<DeleteRoadMapItemCommand, Guid>
{
	public DeleteRoadMapItemCommandHandler(
		ILogger logger,
		IUnitOfWork unitOfWork,
		IMediator mediator) : base(logger, unitOfWork, mediator) { }

	public override async Task<Result<Guid>> Handle(
		DeleteRoadMapItemCommand request,
		CancellationToken cancellationToken)
	{
		var trip = await UnitOfWork.TripRepository.FindById(request.TripId);
		if (trip is null)
			return "Trip not found";

		var item = await UnitOfWork.RoadMapItemRepository.FindById(request.ItemId);
		if (item is null)
			return "Road map item not found";

		await UnitOfWork.RoadMapItemRepository.Delete(request.ItemId);

		return Result<Guid>.Success(request.ItemId);
	}
}
