using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;

namespace Trips.Application.Invitations.Commands.RevokeEmailInvitation;

public record RevokeEmailInvitationCommand(
    Guid TripId,
    Guid InvitationId,
    Guid UserId
) : ICommand<Result>;
