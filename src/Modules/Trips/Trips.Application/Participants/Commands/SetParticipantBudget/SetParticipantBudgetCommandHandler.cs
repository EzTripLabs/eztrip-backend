using MediatR;
using Microsoft.Extensions.Logging;
using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;
using Trips.Domain.Repositories;

namespace Trips.Application.Participants.Commands.SetParticipantBudget;

public sealed class SetParticipantBudgetCommandHandler : CommandHandler<SetParticipantBudgetCommand>
{
	public SetParticipantBudgetCommandHandler(ILogger logger, IUnitOfWork unitOfWork, IMediator mediator)
		: base(logger, unitOfWork, mediator) { }

	public async override Task<Result> Handle(SetParticipantBudgetCommand request, CancellationToken cancellationToken)
	{
		if (request.Amount <= 0)
			return "Amount must be greater than zero";

		if (string.IsNullOrWhiteSpace(request.Currency))
			return "Currency is required";

		var participant = await UnitOfWork.ParticipantRepository.FindByTripIdAndUserId(request.TripId, request.UserId);

		if (participant is null or { Active: false })
			return "Participant not found.";

		participant.SetBudget(request.Amount, request.Currency);

		await UnitOfWork.ParticipantRepository.Update(participant);

		return Result.Success();
	}
}
