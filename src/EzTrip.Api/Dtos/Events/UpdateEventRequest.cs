namespace EzTrip.Api.Dtos.Events;

public sealed record UpdateEventRequest(
	DateTime StartAt,
	DateTime? EndAt,
	string Name,
	string? Address,
	string? Description,
	string? AvgCost
);
