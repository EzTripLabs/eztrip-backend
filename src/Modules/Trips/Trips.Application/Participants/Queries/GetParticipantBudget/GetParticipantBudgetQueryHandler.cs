using Trips.Application.Abstractions;
using Trips.Domain.Aggregates.Trip.Participant;
using Trips.Domain.Repositories;

namespace Trips.Application.Participants.Queries.GetParticipantBudget;

public sealed class GetParticipantBudgetQueryHandler : IQueryHandler<GetParticipantBudgetQuery, ParticipantBudgetSummary?>
{
	private readonly IUnitOfWork unitOfWork;

	public GetParticipantBudgetQueryHandler(IUnitOfWork unitOfWork)
	{
		this.unitOfWork = unitOfWork;
	}

	public async Task<ParticipantBudgetSummary?> Handle(GetParticipantBudgetQuery request, CancellationToken cancellationToken)
	{
		var participant = await unitOfWork.ParticipantRepository.FindByTripIdAndUserId(request.TripId, request.UserId);

		if (participant?.Budget is not decimal amount || participant.BudgetCurrency is not string currency)
			return null;

		var used = await unitOfWork.ExpenseRepository.SumOwedAmountByUser(request.TripId, request.UserId, currency);

		return ParticipantBudgetSummary.Create(amount, currency, used);
	}
}
