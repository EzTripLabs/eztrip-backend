using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;

namespace Trips.Application.Events.Commands.AddEventParticipants;

public record AddEventParticipantsCommand(
	Guid TripId,
	Guid EventId,
	List<Guid> UserIds
) : ICommand<Result<Guid>>;
