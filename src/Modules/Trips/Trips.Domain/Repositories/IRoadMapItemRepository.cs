using Trips.Domain.Entities.Trip.RoadMap;

namespace Trips.Domain.Repositories;

public interface IRoadMapItemRepository
{
	Task Insert(RoadMapItem item);
	Task BulkInsert(IEnumerable<RoadMapItem> items);
	Task<RoadMapItem?> FindById(Guid id);
	Task<IEnumerable<RoadMapItem>> FindByRoadMapId(Guid roadMapId);
	Task Update(RoadMapItem item);
	Task Delete(Guid id);
}
