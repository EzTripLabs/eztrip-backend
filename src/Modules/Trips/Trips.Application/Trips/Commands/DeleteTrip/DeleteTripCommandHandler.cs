using MediatR;
using Microsoft.Extensions.Logging;
using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;
using Trips.Domain.Repositories;

namespace Trips.Application.Trips.Commands.DeleteTrip;

public sealed class DeleteTripCommandHandler : CommandHandler<DeleteTripCommand>
{
	public DeleteTripCommandHandler(ILogger logger, IUnitOfWork unitOfWork, IMediator mediator)
		: base(logger, unitOfWork, mediator) { }

	public override async Task<Result> Handle(DeleteTripCommand request, CancellationToken cancellationToken)
	{
		var trip = await UnitOfWork.TripRepository.FindById(request.TripId);

		if (trip is null)
		{
			return Result.Failure("Trip not found.");
		}

		var requester = await UnitOfWork.ParticipantRepository
			.FindByTripIdAndUserId(request.TripId, request.RequesterUserId);

		if (requester is null || requester.Active is false)
		{
			return Result.Failure("Participant not found.");
		}

		if (requester.IsAdmin is false)
		{
			return Result.Failure("Only admin can delete this trip.");
		}

		trip.MarkAsDeleted(request.RequesterUserId);

		DomainEvents.AddRange(trip.GetDomainEvents());

		await UnitOfWork.TripRepository.Update(trip);

		await DispatchDomainEventsAsync(cancellationToken);

		return Result.Success();
	}
}
