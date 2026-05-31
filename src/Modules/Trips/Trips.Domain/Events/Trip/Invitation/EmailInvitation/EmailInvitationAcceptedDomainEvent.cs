using Trips.Domain.Primitives;

namespace Trips.Domain.Events.Trip.Invitation.EmailInvitation;

public sealed record EmailInvitationAcceptedDomainEvent(
    Guid InvitationId,
    Guid TripId,
    string Email
) : IDomainEvent;
