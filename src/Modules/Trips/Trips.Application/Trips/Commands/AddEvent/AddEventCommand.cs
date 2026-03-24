using Trips.Application.Abstractions;

namespace Trips.Application.Trips.Commands.AddEvent;

public record AddEventCommand(
	Guid TripId,
	DateTime Date,
	string Name,
	string? Address,
	string? Description,
	string? AvgCost,
	List<Guid>? ParticipantIds
) : ICommand<Result<Guid>>;
