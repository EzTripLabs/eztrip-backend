namespace EzTrip.Api.Dtos.Events;

public sealed record UpdateEventRequest(
	string Name,
	string Description,
	string Address,
	DateTime StartAt,
	DateTime? EndAt,
	string? AvgCost,
	string? ActivityType
);
