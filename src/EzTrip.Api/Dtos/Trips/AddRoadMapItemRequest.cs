namespace EzTrip.Api.Dtos.Trips;

public record AddRoadMapItemRequest(
	DateTime Date,
	string Name,
	string? Address,
	string? Description,
	string? AvgCost
);
