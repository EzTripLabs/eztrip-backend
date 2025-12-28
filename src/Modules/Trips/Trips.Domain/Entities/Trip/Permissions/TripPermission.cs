using Trips.Domain.Primitives;

namespace Trips.Domain.Entities.Trip.Permissions;

public class TripPermission : Entity
{
	public Guid TripId { get; private set; }
	public string Module { get; private set; }
	public string Value { get; private set; }

	private TripPermission() { }

	public TripPermission(
		Guid tripId,
		string module,
		string value
	)
	{
		TripId = tripId;
		Module = module;
		Value = value;
	}

	public static TripPermission Create(Guid tripId, string module, string value)
	{
		return new TripPermission()
		{
			TripId = tripId,
			Module = module,
			Value = value,
		};
	}
}
