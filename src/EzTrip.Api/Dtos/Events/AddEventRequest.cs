namespace EzTrip.Api.Dtos.Events;

public sealed record AddEventRequest(
	DateTime StartAt,
	DateTime? EndAt,
	string Name,
	string? Address,
	string? Description,
	string? AvgCost,
	List<Guid>? ParticipantIds
);
