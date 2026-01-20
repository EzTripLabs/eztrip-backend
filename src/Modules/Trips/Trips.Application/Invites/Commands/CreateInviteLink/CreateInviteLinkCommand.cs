using Trips.Application.Abstractions;

namespace Trips.Application.Invites.Commands.CreateInviteLink;

public record CreateInviteLinkCommand(
	Guid TripId,
	Guid UserId,
	DateTime ExpiresAt
) : ICommand<Result<CreateInviteLinkResult>>;

public sealed record CreateInviteLinkResult(
	Guid InviteLinkId,
	string InviteUrl,
	DateTime ExpiresAt
);
