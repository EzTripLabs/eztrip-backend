using Trips.Application.Abstractions;
using Trips.Domain.Aggregates.Trip.PackingList;
using Trips.Domain.Repositories;

namespace Trips.Application.PackingList.Queries.FindPackingList;

public sealed class FindPackingListQueryHandler : IQueryHandler<FindPackingListQuery, PackingListSummary>
{
	private readonly IUnitOfWork unitOfWork;

	public FindPackingListQueryHandler(IUnitOfWork unitOfWork)
	{
		this.unitOfWork = unitOfWork;
	}

	public async Task<PackingListSummary> Handle(FindPackingListQuery request, CancellationToken cancellationToken)
	{
		return await unitOfWork.PackingListRepository.FindSummary(request.TripId, request.UserId);
	}
}
