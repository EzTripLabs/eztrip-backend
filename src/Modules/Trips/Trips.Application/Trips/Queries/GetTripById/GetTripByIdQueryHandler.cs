using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;
using Trips.Domain.Aggregates.Trip;
using Trips.Domain.Aggregates.Trip.Participant;
using Trips.Domain.Repositories;

namespace Trips.Application.Trips.Queries.GetTripById;

public class GetTripByIdQueryHandler : IQueryHandler<GetTripByIdQuery, TripSummary>
{
	private readonly IUnitOfWork unitOfWork;

	public GetTripByIdQueryHandler(IUnitOfWork unitOfWork)
	{
		this.unitOfWork = unitOfWork;
	}

	public async Task<TripSummary> Handle(GetTripByIdQuery request, CancellationToken cancellationToken)
	{
		var trip = await unitOfWork.TripRepository.FindById(request.TripId);

		if (trip is null)
		{
			return null;
		}

		var participantsSummaries = await unitOfWork.ParticipantRepository.FindSummariesByTripsIds([request.TripId]);

		var budget = await BuildRequesterBudgetAsync(request.TripId, request.RequesterUserId);

		var tripSummary = new TripSummary(trip, participantsSummaries, budget);

		return tripSummary;
	}

	// O orçamento é pessoal: só calculamos o do participante que fez a requisição.
	private async Task<ParticipantBudgetSummary?> BuildRequesterBudgetAsync(Guid tripId, Guid? requesterUserId)
	{
		if (requesterUserId is not Guid userId)
			return null;

		var participant = await unitOfWork.ParticipantRepository.FindByTripIdAndUserId(tripId, userId);

		if (participant?.Budget is not decimal amount || participant.BudgetCurrency is not string currency)
			return null;

		var used = await unitOfWork.ExpenseRepository.SumOwedAmountByUser(tripId, userId, currency);

		return ParticipantBudgetSummary.Create(amount, currency, used);
	}
}
