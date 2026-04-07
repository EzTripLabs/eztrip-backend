using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;

namespace Trips.Application.Trips.Commands.RemoveEventParticipant;

public record RemoveEventParticipantCommand(
	Guid TripId,
	Guid EventId,
	Guid UserId
) : ICommand<Result<Guid>>;
