using Trips.Domain.Entities.Trip;
using Trips.Domain.Entities.Trip.Permissions;

namespace Trips.Domain.Repositories;

public interface ITripRepository
{
	public Task Insert(Trip trip);
	public Task Update(Trip trip);
	public Task<Trip> FindById(Guid id);


	#region Permissions

	public Task UpsertPermissions(IEnumerable<TripPermission> tripPermissions);

	#endregion
}
