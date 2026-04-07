using System.Security.Cryptography;
using System.Text;
using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;
using Trips.Domain.Entities.Trip.Invitation;
using Trips.Domain.Repositories;

namespace Trips.Application.Invitations.Queries.ValidateInvitationLink;

public class ValidateInvitationLinkQueryHandler : IQueryHandler<ValidateInvitationLinkQuery, Result<InvitationLink>>
{
	private readonly IUnitOfWork unitOfWork;

	public ValidateInvitationLinkQueryHandler(IUnitOfWork unitOfWork)
	{
		this.unitOfWork = unitOfWork;
	}

	public async Task<Result<InvitationLink>> Handle(ValidateInvitationLinkQuery request, CancellationToken cancellationToken)
	{
		var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(request.InvitationPublicToken));

		var tokenHash = Convert.ToBase64String(bytes);

		var invitationLink = await unitOfWork.InvitationLinkRepository.FindByTokenHash(tokenHash);

		if (invitationLink is null)
			return "Invitation not found.";

		if (invitationLink.Revoked)
			return "The invitation link has been revoked.";

		if (invitationLink.ExpiresAt <= DateTime.UtcNow)
			return "The invitation link has expired.";

		var trip = await unitOfWork.TripRepository.FindById(invitationLink.TripId);

		if (trip is null)
			return "The trip is no longer active.";

		return Result<InvitationLink>.Success(invitationLink);
	}
}
