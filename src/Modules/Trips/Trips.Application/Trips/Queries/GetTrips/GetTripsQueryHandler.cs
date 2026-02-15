using Trips.Application.Abstractions;
using Trips.Domain.Aggregates.Trip;
using Trips.Domain.Repositories;

namespace Trips.Application.Trips.Queries.GetTrips;

public class GetTripsQueryHandler : IQueryHandler<GetTripsQuery, IEnumerable<TripSummary>>
{
	private readonly IUnitOfWork unitOfWork;

	public GetTripsQueryHandler(IUnitOfWork unitOfWork) => this.unitOfWork = unitOfWork;

	public async Task<IEnumerable<TripSummary>> Handle(GetTripsQuery request, CancellationToken cancellationToken)
	{
		var trips = await unitOfWork.TripRepository.FindAllByUserId(request.UserId);

		var tripsIds = trips.Select(t => t.Id);

		var participantsSummaries = await unitOfWork.ParticipantRepository.FindSummariesByTripsIds(tripsIds);

		var tripsSummaries = trips.Select(trip => new TripSummary(trip, participantsSummaries.Where(ps => ps.TripId == trip.Id)));

		return tripsSummaries;
	}
}
