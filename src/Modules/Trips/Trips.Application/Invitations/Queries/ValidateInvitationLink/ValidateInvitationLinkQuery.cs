using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;
using Trips.Domain.Entities.Trip.Invitation;

namespace Trips.Application.Invitations.Queries.ValidateInvitationLink;

public record ValidateInvitationLinkQuery(string InvitationPublicToken) : IQuery<Result<InvitationLink>>;
