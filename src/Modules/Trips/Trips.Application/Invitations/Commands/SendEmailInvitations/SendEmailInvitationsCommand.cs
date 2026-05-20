using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;

namespace Trips.Application.Invitations.Commands.SendEmailInvitations;

public record SendEmailInvitationsCommand(
    Guid TripId,
    Guid InviterId,
    IEnumerable<string> Emails
) : ICommand<Result<SendEmailInvitationsResult>>;

public sealed record SendEmailInvitationsResult(
    int Sent,
    IReadOnlyList<EmailInvitationError> Errors
);

public sealed record EmailInvitationError(
    string Email,
    string Error,
    Dictionary<string, string>? ErrorValues
);
