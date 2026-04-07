using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;

namespace Trips.Application.Trips.Commands.UpdateEvent;

public record UpdateEventCommand(
	Guid TripId,
	Guid ItemId,
	DateTime StartAt,
	DateTime? EndAt,
	string Name,
	string? Address,
	string? Description,
	string? AvgCost
) : ICommand<Result<Guid>>;
