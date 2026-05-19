using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;

namespace Trips.Application.Events.Commands.RemoveEventParticipant;

public record RemoveEventParticipantCommand(
	Guid TripId,
	Guid EventId,
	Guid UserId,
	Guid RequesterUserId,
	bool RequesterCanManage
) : ICommand<Result<Guid>>;
