using Trips.Domain.Entities.Trip.RoadMap;

namespace Trips.Domain.Repositories;

public interface IRoadMapRepository
{
	Task Insert(RoadMap roadMap);
	Task<RoadMap> FindByTripId(Guid tripId);
}
