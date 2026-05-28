namespace EzTrip.Api.RealTime.Hubs.User.Messages;

public sealed record EmailInvitationCreatedMessage(
    Guid InvitationId,
    Guid TripId,
    string Email,
    DateTime ExpiresAt
);
