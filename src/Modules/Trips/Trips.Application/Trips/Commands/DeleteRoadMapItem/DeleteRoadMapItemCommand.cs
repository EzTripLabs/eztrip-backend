using Trips.Application.Abstractions;

namespace Trips.Application.Trips.Commands.DeleteRoadMapItem;

public record DeleteRoadMapItemCommand(
	Guid TripId,
	Guid ItemId
) : ICommand<Result<Guid>>
{ }
