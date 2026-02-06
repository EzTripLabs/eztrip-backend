using Trips.Application.Abstractions;
using Trips.Domain.Aggregates.Trip.Invitation;
using Trips.Domain.Repositories;

namespace Trips.Application.AccessRequests.Queries.FindAccessRequests;

public sealed class FindAccessRequestsQueryHandler : IQueryHandler<FindAccessRequestsQuery, IEnumerable<AccessRequestSummary>>
{
	private readonly IUnitOfWork unitOfWork;

	public FindAccessRequestsQueryHandler(IUnitOfWork unitOfWork)
	{
		this.unitOfWork = unitOfWork;
	}

	public async Task<IEnumerable<AccessRequestSummary>> Handle(FindAccessRequestsQuery request, CancellationToken cancellationToken)
	{
		return await unitOfWork.AccessRequestRepository.FindAllSummariesByTripId(request.TripId);
	}
}
