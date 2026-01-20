namespace Trips.Domain.ValueObjects.Invites;

public enum InviteLinkInvalidReason
{
	NotFound,
	Expired,
	Revoked,
	TripInactive
}

public sealed record InviteLinkValidationResult(
	bool IsValid,
	Guid? TripId,
	string? TripName,
	DateTime? ExpiresAt,
	InviteLinkInvalidReason? InvalidReason
);
