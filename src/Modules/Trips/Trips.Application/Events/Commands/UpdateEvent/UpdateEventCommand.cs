using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;

namespace Trips.Application.Events.Commands.UpdateEvent;

public record UpdateEventCommand(
	Guid TripId,
	Guid EventId,
	Guid RequesterUserId,
	DateTime StartAt,
	DateTime? EndAt,
	string Name,
	string? Address,
	string? Description,
	string? AvgCost,
	string? ActivityType
) : ICommand<Result<Guid>>;
