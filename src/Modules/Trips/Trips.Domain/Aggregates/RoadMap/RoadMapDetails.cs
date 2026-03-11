using Trips.Domain.Entities.Trip.RoadMap;

namespace Trips.Domain.Aggregates.RoadMap;

public class RoadMapDetails
{
	public Guid Id { get; private set; }
	public Guid TripId { get; private set; }
	public DateTime CreatedAt { get; private set; }
	public DateTime UpdatedAt { get; private set; }
	public IEnumerable<RoadMapItem> Items { get; private set; }

	public RoadMapDetails(Entities.Trip.RoadMap.RoadMap roadMap, IEnumerable<RoadMapItem> items)
	{
		Id = roadMap.Id;
		TripId = roadMap.TripId;
		CreatedAt = roadMap.CreatedAt;
		UpdatedAt = roadMap.UpdatedAt;
		Items = items;
	}
}
