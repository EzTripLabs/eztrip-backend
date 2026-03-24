namespace EzTrip.Api.Dtos.Trips;

public record UpdateEventRequest(
	DateTime Date,
	string Name,
	string? Address,
	string? Description,
	string? AvgCost
);
