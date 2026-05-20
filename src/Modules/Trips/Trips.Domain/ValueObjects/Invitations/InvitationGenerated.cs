namespace Trips.Domain.ValueObjects.Invitations;

public sealed record InvitationGenerated(
	string InvitationUrl,
	string TokenHash
);
