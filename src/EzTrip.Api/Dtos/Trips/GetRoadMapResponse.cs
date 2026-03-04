using System.Text.Json;
using Trips.Domain.Entities.Trip.RoadMap;

namespace EzTrip.Api.Dtos.Trips;

public class GetRoadMapResponse
{
	public Guid Id { get; }
	public Guid TripId { get; }
	public JsonElement Content { get; }
	public DateTime GeneratedAt { get; }

	public GetRoadMapResponse(RoadMap roadMap)
	{
		Id = roadMap.Id;
		TripId = roadMap.TripId;
		Content = JsonDocument.Parse(roadMap.Content).RootElement;
		GeneratedAt = roadMap.GeneratedAt;
	}
}
