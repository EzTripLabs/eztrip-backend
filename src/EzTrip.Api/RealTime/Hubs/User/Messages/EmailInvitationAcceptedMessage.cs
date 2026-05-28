namespace EzTrip.Api.RealTime.Hubs.User.Messages;

public sealed record EmailInvitationAcceptedMessage(
    Guid InvitationId,
    Guid TripId,
    string Email
);
