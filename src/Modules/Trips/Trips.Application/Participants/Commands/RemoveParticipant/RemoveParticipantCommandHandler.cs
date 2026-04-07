using MediatR;
using Microsoft.Extensions.Logging;
using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;
using Trips.Domain.Repositories;

namespace Trips.Application.Participants.Commands.RemoveParticipant;

public class RemoveParticipantCommandHandler : CommandHandler<RemoveParticipantCommand>
{
	public RemoveParticipantCommandHandler(ILogger logger, IUnitOfWork unitOfWork, IMediator mediator)
		: base(logger, unitOfWork, mediator) { }

	public async override Task<Result> Handle(RemoveParticipantCommand request, CancellationToken cancellationToken)
	{
		var trip = await UnitOfWork.TripRepository.FindById(request.TripId);

		if (trip is null)
			return "Trip not found";

		if (request.RequesterId == request.ParticipantToDeleteId)
			return "It's not possible to remove yourself from the trip.";

		var participantToDelete = await UnitOfWork.ParticipantRepository.FindByTripIdAndUserId(
			request.TripId,
			request.ParticipantToDeleteId
		);

		if (participantToDelete is null or { Active: false })
			return "Participant not found.";

		participantToDelete.RemoveFromTheTrip(request.RequesterId);

		await UnitOfWork.ParticipantRepository.Update(participantToDelete);

		// TODO: Quando tiver tempo criar uma feature de AuditLogs

		DomainEvents.AddRange(participantToDelete.GetDomainEvents());

		await DispatchDomainEventsAsync(cancellationToken);

		return Result.Success();
	}
}
