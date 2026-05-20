using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;
using Trips.Domain.Entities.Trip;

namespace Trips.Application.Invitations.Queries.ValidateEmailInvitation;

public record ValidateEmailInvitationQuery(string Token) : IQuery<Result<ValidateEmailInvitationResult>>;

public sealed record ValidateEmailInvitationResult(
	Trip Trip,
	string Email,
	bool IsAccepted,
	bool IsExpired
);
