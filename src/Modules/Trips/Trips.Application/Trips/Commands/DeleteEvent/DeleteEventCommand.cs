using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;

namespace Trips.Application.Trips.Commands.DeleteEvent;

public record DeleteEventCommand(
	Guid TripId,
	Guid ItemId
) : ICommand<Result<Guid>>;
