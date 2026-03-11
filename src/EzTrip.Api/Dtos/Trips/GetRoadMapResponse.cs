using Trips.Domain.Aggregates.RoadMap;
using Trips.Domain.Entities.Trip.RoadMap;

namespace EzTrip.Api.Dtos.Trips;

public class GetRoadMapResponse
{
	public Guid Id { get; }
	public Guid TripId { get; }
	public DateTime CreatedAt { get; }
	public DateTime UpdatedAt { get; }
	public IEnumerable<RoadMapItemResponse> Items { get; }

	public GetRoadMapResponse(RoadMapDetails details)
	{
		Id = details.Id;
		TripId = details.TripId;
		CreatedAt = details.CreatedAt;
		UpdatedAt = details.UpdatedAt;
		Items = details.Items.Select(i => new RoadMapItemResponse(i));
	}
}

public class RoadMapItemResponse
{
	public Guid Id { get; }
	public DateTime Date { get; }
	public string Name { get; }
	public TimeOnly ExpectedTime { get; }
	public string? Address { get; }
	public string? Description { get; }
	public string? AvgCost { get; }

	public RoadMapItemResponse(RoadMapItem item)
	{
		Id = item.Id;
		Date = item.Date;
		Name = item.Name;
		ExpectedTime = item.ExpectedTime;
		Address = item.Address;
		Description = item.Description;
		AvgCost = item.AvgCost;
	}
}
