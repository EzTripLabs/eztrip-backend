using Trips.Application.Abstractions;
using Trips.Domain.Entities.Trip.RoadMap;
using Trips.Domain.Repositories;

public class GetRoadMapByTripIdQueryHandler : IQueryHandler<GetRoadMapByTripIdQuery, RoadMap>
{
	private readonly IUnitOfWork unitOfWork;

	public GetRoadMapByTripIdQueryHandler(IUnitOfWork unitOfWork)
	{
		this.unitOfWork = unitOfWork;
	}

	public async Task<RoadMap> Handle(GetRoadMapByTripIdQuery request, CancellationToken cancellationToken)
	{
		var roadMap = await unitOfWork.RoadMapRepository.FindByTripId(request.TripId);

		return roadMap;
	}
}
