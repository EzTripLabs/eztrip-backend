using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;

namespace Trips.Application.Invitations.Queries.GetEmailInvitations;

public record GetEmailInvitationsQuery(Guid TripId) : IQuery<Result<IEnumerable<EmailInvitationItemResponse>>>;
