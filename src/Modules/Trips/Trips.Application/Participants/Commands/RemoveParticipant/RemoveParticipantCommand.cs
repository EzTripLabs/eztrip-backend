using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;

namespace Trips.Application.Participants.Commands.RemoveParticipant;

public sealed record RemoveParticipantCommand(
	Guid TripId,
	Guid RequesterId,
	Guid ParticipantToDeleteId
) : ICommand<Result>;
