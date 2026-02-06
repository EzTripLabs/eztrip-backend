using Trips.Domain.Entities.Trip;
using Trips.Domain.Entities.Trip.Permissions;

namespace Trips.Domain.Repositories;

public interface ITripRepository
{
	public Task Insert(Trip trip);
	public Task Update(Trip trip);
	public Task<Trip> FindById(Guid id);
	public Task<IEnumerable<Trip>> FindAllByUserId(Guid userId);


	#region Permissions

	public Task UpsertPermissions(TripPermissions tripPermissions);
	public Task<TripPermissions> FindTripPermissons(Guid tripId);

	#endregion
}
