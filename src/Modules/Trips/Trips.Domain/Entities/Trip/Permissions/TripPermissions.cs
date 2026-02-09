using Trips.Domain.Primitives;
using Trips.Domain.ValueObjects;

namespace Trips.Domain.Entities.Trip.Permissions;

public class TripPermissions : Entity
{
	public Guid TripId { get; private set; }
	public IEnumerable<Permission> Permissions { get; private set; }

	private TripPermissions() { }

	public TripPermissions(
		Guid tripId,
		IEnumerable<Permission> permissions
	)
	{
		TripId = tripId;
		Permissions = permissions;
	}

	public static TripPermissions Create(Guid tripId, IEnumerable<Permission> permissions)
	{
		return new TripPermissions()
		{
			TripId = tripId,
			Permissions = permissions,
		};
	}
}
