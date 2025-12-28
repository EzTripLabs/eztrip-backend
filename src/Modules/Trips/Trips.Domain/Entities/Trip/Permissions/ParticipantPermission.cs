using Trips.Domain.Primitives;

namespace Trips.Domain.Entities.Trip.Permissions;

public class ParticipantPermission : Entity
{
	public Guid TripId { get; private set; }
	public Guid UserId { get; private set; }
	public string Module { get; private set; }
	public string Value { get; private set; }

	private ParticipantPermission() { }

	public ParticipantPermission(
		Guid tripId,
		Guid userId,
		string module,
		string value
	)
	{
		TripId = tripId;
		UserId = userId;
		Module = module;
		Value = value;
	}

	public static ParticipantPermission Create(Guid tripId, Guid userId, string module, string value)
	{
		return new ParticipantPermission()
		{
			TripId = tripId,
			UserId = userId,
			Module = module,
			Value = value,
		};
	}

	public static ParticipantPermission CreateBasedOnTripPermission(Guid userId, TripPermission tripPermission)
	{
		return new ParticipantPermission()
		{
			TripId = tripPermission.TripId,
			UserId = userId,
			Module = tripPermission.Module,
			Value = tripPermission.Value,
		};
	}
}
