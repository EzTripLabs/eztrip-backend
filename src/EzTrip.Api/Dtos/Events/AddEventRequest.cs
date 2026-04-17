namespace EzTrip.Api.Dtos.Events;

public sealed record AddEventRequest(
	string Name,
	string Description,
	string Address,
	DateTime StartAt,
	DateTime? EndAt,
	string? AvgCost,
	List<Guid> ParticipantIds
);
