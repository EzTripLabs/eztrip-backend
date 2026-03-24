namespace EzTrip.Api.Dtos.Trips;

public record AddEventRequest(
	DateTime Date,
	string Name,
	string? Address,
	string? Description,
	string? AvgCost,
	List<Guid>? ParticipantIds
);
