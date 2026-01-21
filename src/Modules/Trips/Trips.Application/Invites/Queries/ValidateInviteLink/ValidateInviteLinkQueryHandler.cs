using System.Security.Cryptography;
using System.Text;
using Trips.Application.Abstractions;
using Trips.Domain.Repositories;

namespace Trips.Application.Invites.Queries.ValidateInviteLink;

public class ValidateInviteLinkQueryHandler : IQueryHandler<ValidateInviteLinkQuery, Result<Guid>>
{
	private readonly IUnitOfWork unitOfWork;

	public ValidateInviteLinkQueryHandler(IUnitOfWork unitOfWork)
	{
		this.unitOfWork = unitOfWork;
	}

	public async Task<Result<Guid>> Handle(ValidateInviteLinkQuery request, CancellationToken cancellationToken)
	{
		var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(request.InvitePublicToken));

		var tokenHash = Convert.ToBase64String(bytes);

		var inviteLink = await unitOfWork.InviteLinkRepository.FindByTokenHash(tokenHash);

		if (inviteLink is null)
			return "Invite not found.";

		if (inviteLink.Revoked)
			return "The invite link has been revoked.";

		if (inviteLink.ExpiresAt <= DateTime.UtcNow)
			return "The invitation link has expired.";

		var trip = await unitOfWork.TripRepository.FindById(inviteLink.TripId);

		if (trip is null)
			return "The trip is no longer active.";

		return Result<Guid>.Success(trip.Id);
	}
}
