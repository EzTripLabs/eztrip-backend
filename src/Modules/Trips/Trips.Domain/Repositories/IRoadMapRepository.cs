using Trips.Domain.Entities.Trip.RoadMap;

namespace Trips.Domain.Repositories;

public interface IRoadMapRepository
{
	Task Insert(RoadMap roadMap);
	Task BulkInsert(IEnumerable<RoadMap> roadMaps);
	Task<RoadMap?> FindById(Guid id);
	Task<IEnumerable<RoadMap>> FindByTripId(Guid tripId);
	Task Update(RoadMap roadMap);
	Task Delete(Guid id);
	Task DeleteByTripId(Guid tripId);
}
