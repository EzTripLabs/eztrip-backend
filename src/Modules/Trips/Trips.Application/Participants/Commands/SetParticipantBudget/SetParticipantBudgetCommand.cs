using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;

namespace Trips.Application.Participants.Commands.SetParticipantBudget;

public sealed record SetParticipantBudgetCommand(
	Guid TripId,
	Guid UserId,
	decimal Amount,
	string Currency
) : ICommand<Result>;
