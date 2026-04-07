using MediatR;
using Microsoft.Extensions.Logging;
using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;
using Trips.Domain.Repositories;

namespace Trips.Application.Trips.Commands.DeleteEvent;

public class DeleteEventCommandHandler : CommandHandler<DeleteEventCommand, Guid>
{
	public DeleteEventCommandHandler(
		ILogger logger,
		IUnitOfWork unitOfWork,
		IMediator mediator) : base(logger, unitOfWork, mediator) { }

	public override async Task<Result<Guid>> Handle(
		DeleteEventCommand request,
		CancellationToken cancellationToken)
	{
		var trip = await UnitOfWork.TripRepository.FindById(request.TripId);
		if (trip is null)
			return "Trip not found";

		var ev = await UnitOfWork.EventRepository.FindById(request.ItemId);
		if (ev is null)
			return "Event not found";

		await UnitOfWork.EventRepository.Delete(request.ItemId);

		return Result<Guid>.Success(request.ItemId);
	}
}
