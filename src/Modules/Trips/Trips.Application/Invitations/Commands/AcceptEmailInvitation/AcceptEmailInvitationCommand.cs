using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;

namespace Trips.Application.Invitations.Commands.AcceptEmailInvitation;

public record AcceptEmailInvitationCommand(
	string Token,
	Guid UserId
) : ICommand<Result<Guid>>;
