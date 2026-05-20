namespace EzTrip.Api.RealTime.Hubs.User.Messages;

public sealed record EmailInvitationRevokedMessage(
    Guid InvitationId,
    Guid TripId,
    string Email
);
