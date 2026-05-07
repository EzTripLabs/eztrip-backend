using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;
using Trips.Domain.Aggregates.Trip;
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

		var tripSummary = new TripSummary(trip, participantsSummaries);

		return tripSummary;
	}
}
