using Trips.Domain.Primitives;

namespace Trips.Domain.Entities.Trip.RoadMap;

public class RoadMap : Entity
{
	public Guid Id { get; private set; }
	public Guid TripId { get; private set; }
	public DateTime CreatedAt { get; private set; }
	public DateTime UpdatedAt { get; private set; }

	private RoadMap() { }

	public RoadMap(
		Guid id,
		Guid tripId,
		DateTime createdAt,
		DateTime updatedAt
	)
	{
		Id = id;
		TripId = tripId;
		CreatedAt = createdAt;
		UpdatedAt = updatedAt;
	}

	public static RoadMap Create(Guid tripId)
	{
		return new RoadMap()
		{
			Id = Guid.CreateVersion7(),
			TripId = tripId,
			CreatedAt = DateTime.UtcNow,
			UpdatedAt = DateTime.UtcNow
		};
	}
}
