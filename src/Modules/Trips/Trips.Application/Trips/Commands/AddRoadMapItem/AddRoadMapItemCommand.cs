using Trips.Application.Abstractions;

namespace Trips.Application.Trips.Commands.AddRoadMapItem;

public record AddRoadMapItemCommand(
	Guid TripId,
	DateTime Date,
	string Name,
	string? Address,
	string? Description,
	string? AvgCost
) : ICommand<Result<Guid>>;
