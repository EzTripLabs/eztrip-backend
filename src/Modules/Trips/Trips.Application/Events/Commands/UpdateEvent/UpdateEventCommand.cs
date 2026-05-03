using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;

namespace Trips.Application.Events.Commands.UpdateEvent;

public record UpdateEventCommand(
	Guid TripId,
	Guid EventId,
	Guid RequesterUserId,
	bool RequesterCanManage,
	DateTime StartAt,
	DateTime? EndAt,
	string Name,
	string? Address,
	string? Description,
	string? AvgCost
) : ICommand<Result<Guid>>;
