namespace EzTrip.Api.Dtos.Trips;

public record UpdateEventRequest(
	DateTime StartAt,
	DateTime? EndAt,
	string Name,
	string? Address,
	string? Description,
	string? AvgCost
);
