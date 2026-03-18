using Trips.Domain.Entities.Trip.RoadMap;

namespace EzTrip.Api.Dtos.Trips;

public class GetRoadMapResponse
{
	public IEnumerable<RoadMapItemResponse> Items { get; }

	public GetRoadMapResponse(IEnumerable<RoadMap> roadMaps)
	{
		Items = roadMaps.Select(r => new RoadMapItemResponse(r));
	}
}

public class RoadMapItemResponse
{
	public Guid Id { get; }
	public DateTime Date { get; }
	public string Name { get; }
	public string? Address { get; }
	public string? Description { get; }
	public string? AvgCost { get; }

	public RoadMapItemResponse(RoadMap roadMap)
	{
		Id = roadMap.Id;
		Date = roadMap.Date;
		Name = roadMap.Name;
		Address = roadMap.Address;
		Description = roadMap.Description;
		AvgCost = roadMap.AvgCost;
	}
}
