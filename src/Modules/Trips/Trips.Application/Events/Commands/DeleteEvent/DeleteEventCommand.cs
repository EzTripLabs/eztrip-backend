using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;

namespace Trips.Application.Events.Commands.DeleteEvent;

public record DeleteEventCommand(
	Guid TripId,
	Guid EventId,
	Guid RequesterUserId
) : ICommand<Result<Guid>>;
