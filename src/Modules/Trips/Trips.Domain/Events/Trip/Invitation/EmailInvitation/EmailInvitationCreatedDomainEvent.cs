using Trips.Domain.Primitives;

namespace Trips.Domain.Events.Trip.Invitation.EmailInvitation;

public sealed record EmailInvitationCreatedDomainEvent(
    Guid InvitationId,
    Guid TripId,
    string Email,
    DateTime ExpiresAt
) : IDomainEvent;
