using MediatR;
using Microsoft.Extensions.Logging;
using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;
using Trips.Domain.Repositories;

namespace Trips.Application.Trips.Commands.UpdateTrip;

public sealed class UpdateTripCommandHandler : CommandHandler<UpdateTripCommand>
{
	public UpdateTripCommandHandler(ILogger logger, IUnitOfWork unitOfWork, IMediator mediator)
		: base(logger, unitOfWork, mediator) { }

	public async override Task<Result> Handle(UpdateTripCommand request, CancellationToken cancellationToken)
	{
		var trip = await UnitOfWork.TripRepository.FindById(request.TripId);

		if (trip is null)
		{
			return Result.Failure($"Trip not found.");
		}

		trip.Update(
			request.Name,
			request.Destination,
			request.StartAt,
			request.EndAt
		);

		DomainEvents.AddRange(trip.GetDomainEvents());

		await UnitOfWork.TripRepository.Update(trip);

		await DispatchDomainEventsAsync(cancellationToken);

		return Result.Success();
	}
}
