using Trips.Domain.Primitives;
using Trips.Domain.ValueObjects;

namespace Trips.Domain.Entities.Trip.Permissions;

public class ParticipantPermissions : Entity
{
	public Guid TripId { get; private set; }
	public Guid UserId { get; private set; }
	public IEnumerable<Permission> Permissions { get; private set; }

	private ParticipantPermissions() { }

	public ParticipantPermissions(
		Guid tripId,
		Guid userId,
		IEnumerable<Permission> permissions
	)
	{
		TripId = tripId;
		UserId = userId;
		Permissions = permissions;
	}

	public static ParticipantPermissions Create(Guid tripId, Guid userId, IEnumerable<Permission> permissions)
	{
		return new ParticipantPermissions()
		{
			TripId = tripId,
			UserId = userId,
			Permissions = permissions,
		};
	}

	public static ParticipantPermissions CreateBasedOnTripPermission(Guid userId, TripPermissions tripPermission)
	{
		return new ParticipantPermissions()
		{
			TripId = tripPermission.TripId,
			UserId = userId,
			Permissions = tripPermission.Permissions,
		};
	}
}
