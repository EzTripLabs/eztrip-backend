namespace Trips.Domain.ValueObjects.Invites;

public sealed record InviteLinkGenerated(
	string InviteLinkUrl,
	string TokenHash
);
