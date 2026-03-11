namespace EzTrip.Api.Dtos.Trips;

public record UpdateRoadMapItemRequest(
	DateTime Date,
	string Name,
	TimeOnly ExpectedTime,
	string? Address,
	string? Description,
	string? AvgCost
);
