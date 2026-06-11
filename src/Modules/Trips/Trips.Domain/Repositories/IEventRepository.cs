using Trips.Domain.Entities.Trip.Event;

namespace Trips.Domain.Repositories;

public interface IEventRepository
{
	Task Insert(Event ev);
	public Task BulkInsert(IEnumerable<Event> events);
	public Task<Event?> FindById(Guid id);
	public Task<IEnumerable<Guid>> FindEventExpensesIds(Guid eventId);
	public Task<Dictionary<Guid, IEnumerable<Guid>>> FindEventsExpensesIds(IEnumerable<Guid> eventsIds);
	public Task<IEnumerable<Event>> FindByTripId(Guid tripId);
	public Task Update(Event ev);
	public Task Delete(Guid id);
	public Task DeleteByTripId(Guid tripId);
}
