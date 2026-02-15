namespace Trips.Domain.ValueObjects.Invitations;

public sealed record InvitationLinkGenerated(
	string InvitationLinkUrl,
	string TokenHash
);
