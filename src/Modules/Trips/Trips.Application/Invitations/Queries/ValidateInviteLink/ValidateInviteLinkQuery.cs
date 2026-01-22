using Trips.Application.Abstractions;

namespace Trips.Application.Invitations.Queries.ValidateInvitationLink;

public record ValidateInvitationLinkQuery(string InvitationPublicToken) : IQuery<Result<Guid>>;
