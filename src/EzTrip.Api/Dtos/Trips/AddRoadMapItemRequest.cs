namespace EzTrip.Api.Dtos.Trips;

public record AddRoadMapItemRequest(
	DateTime Date,
	string Name,
	TimeOnly ExpectedTime,
	string? Address,
	string? Description,
	string? AvgCost
);
