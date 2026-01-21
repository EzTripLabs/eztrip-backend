using Trips.Application.Abstractions;

namespace Trips.Application.Invites.Queries.ValidateInviteLink;

public record ValidateInviteLinkQuery(string InvitePublicToken) : IQuery<Result<Guid>>;
