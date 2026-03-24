using Trips.Domain.Entities.Trip.Event;

namespace Trips.Domain.Repositories;

public interface IEventRepository
{
	Task Insert(Event ev);
	Task BulkInsert(IEnumerable<Event> events);
	Task<Event?> FindById(Guid id);
	Task<IEnumerable<Event>> FindByTripId(Guid tripId);
	Task Update(Event ev);
	Task Delete(Guid id);
	Task DeleteByTripId(Guid tripId);
}
