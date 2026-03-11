using Trips.Application.Abstractions;

namespace Trips.Application.Trips.Commands.UpdateRoadMapItem;

public record UpdateRoadMapItemCommand(
	Guid TripId,
	Guid ItemId,
	DateTime Date,
	string Name,
	TimeOnly ExpectedTime,
	string? Address,
	string? Description,
	string? AvgCost
) : ICommand<Result<Guid>>
{ }
