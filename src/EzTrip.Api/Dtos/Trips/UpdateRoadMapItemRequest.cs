namespace EzTrip.Api.Dtos.Trips;

public record UpdateRoadMapItemRequest(
	DateTime Date,
	string Name,
	string? Address,
	string? Description,
	string? AvgCost
);
