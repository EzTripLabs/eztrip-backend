using Trips.Application.Abstractions;
using Trips.Domain.Entities.Trip.RoadMap;
using Trips.Domain.Repositories;

namespace Trips.Application.Trips.Queries.GetRoadMapByTripId;

public class GetRoadMapByTripIdQueryHandler : IQueryHandler<GetRoadMapByTripIdQuery, IEnumerable<RoadMap>>
{
	private readonly IUnitOfWork unitOfWork;

	public GetRoadMapByTripIdQueryHandler(IUnitOfWork unitOfWork)
	{
		this.unitOfWork = unitOfWork;
	}

	public async Task<IEnumerable<RoadMap>> Handle(GetRoadMapByTripIdQuery request, CancellationToken cancellationToken)
	{
		return await unitOfWork.RoadMapRepository.FindByTripId(request.TripId);
	}
}
