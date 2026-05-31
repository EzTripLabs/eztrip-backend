using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;

namespace Trips.Application.Events.Commands.AddEvent;

public record AddEventCommand(
	Guid TripId,
	DateTime StartAt,
	DateTime? EndAt,
	string Name,
	string? Address,
	string? Description,
	string? AvgCost,
	string? ActivityType,
	Guid? CreatedBy,
	List<Guid>? ParticipantIds
) : ICommand<Result<Guid>>;
