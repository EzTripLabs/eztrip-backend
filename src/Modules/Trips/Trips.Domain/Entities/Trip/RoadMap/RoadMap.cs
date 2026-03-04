using Trips.Domain.Primitives;

namespace Trips.Domain.Entities.Trip.RoadMap;

public class RoadMap : Entity
{
	public Guid Id { get; private set; }
	public Guid TripId { get; private set; }
	public string Content { get; private set; }
	public DateTime GeneratedAt { get; private set; }

	private RoadMap() { }

	public RoadMap(
		Guid id,
		Guid tripId,
		string content,
		DateTime generatedAt
	)
	{
		Id = id;
		TripId = tripId;
		Content = content;
		GeneratedAt = generatedAt;
	}

	public static RoadMap Create(Guid tripId, string content)
	{
		return new RoadMap()
		{
			Id = Guid.CreateVersion7(),
			TripId = tripId,
			Content = content,
			GeneratedAt = DateTime.UtcNow
		};
	}
}
