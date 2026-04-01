namespace EzTrip.Api.Dtos.Trips;

public record AddEventRequest(
	DateTime StartAt,
	DateTime? EndAt,
	string Name,
	string? Address,
	string? Description,
	string? AvgCost,
	List<Guid>? ParticipantIds
);
