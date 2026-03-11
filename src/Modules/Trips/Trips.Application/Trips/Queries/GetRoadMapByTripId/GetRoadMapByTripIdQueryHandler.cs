using Trips.Application.Abstractions;
using Trips.Domain.Aggregates.RoadMap;
using Trips.Domain.Repositories;

namespace Trips.Application.Trips.Queries.GetRoadMapByTripId;

public class GetRoadMapByTripIdQueryHandler : IQueryHandler<GetRoadMapByTripIdQuery, RoadMapDetails>
{
	private readonly IUnitOfWork unitOfWork;

	public GetRoadMapByTripIdQueryHandler(IUnitOfWork unitOfWork)
	{
		this.unitOfWork = unitOfWork;
	}

	public async Task<RoadMapDetails> Handle(GetRoadMapByTripIdQuery request, CancellationToken cancellationToken)
	{
		var roadMap = await unitOfWork.RoadMapRepository.FindByTripId(request.TripId);

		if (roadMap is null)
			return null;

		var items = await unitOfWork.RoadMapItemRepository.FindByRoadMapId(roadMap.Id);

		return new RoadMapDetails(roadMap, items);
	}
}
