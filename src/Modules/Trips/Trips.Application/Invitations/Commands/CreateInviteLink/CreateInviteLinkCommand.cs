using Trips.Application.Abstractions;

namespace Trips.Application.Invitations.Commands.CreateInvitationLink;

public record CreateInvitationLinkCommand(
	Guid TripId,
	Guid UserId,
	DateTime ExpiresAt
) : ICommand<Result<CreateInvitationLinkResult>>;

public sealed record CreateInvitationLinkResult(
	Guid InvitationLinkId,
	string InvitationUrl,
	DateTime ExpiresAt
);
