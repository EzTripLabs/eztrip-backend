using System.Security.Cryptography;
using System.Text;
using System.Threading;
using Trips.Domain.Repositories;
using Trips.Domain.ValueObjects.Invites;

namespace Trips.Domain.Services.Trip.Invites;

public sealed class InviteLinkValidator
{
	private readonly IUnitOfWork unitOfWork;
	private readonly InviteLinkGenerator inviteLinkGenerator;

	public InviteLinkValidator(IUnitOfWork unitOfWork, InviteLinkGenerator inviteLinkGenerator)
	{
		this.unitOfWork = unitOfWork;
		this.inviteLinkGenerator = inviteLinkGenerator;
	}

	public async Task<InviteLinkValidationResult> ValidateAsync(string publicToken)
	{
		var tokenHash = Hash(publicToken);

		var inviteLink = await unitOfWork.InviteLinkRepository.FindByTokenHash(tokenHash);

		if (inviteLink is null)
			return Invalid(InviteLinkInvalidReason.NotFound);

		if (inviteLink.Revoked)
			return Invalid(InviteLinkInvalidReason.Revoked);

		if (inviteLink.ExpiresAt <= DateTime.UtcNow)
			return Invalid(InviteLinkInvalidReason.Expired);

		var trip = await unitOfWork.TripRepository.FindById(inviteLink.TripId);

		if (trip is null)
			return Invalid(InviteLinkInvalidReason.TripInactive);

		return new InviteLinkValidationResult(
			IsValid: true,
			TripId: trip.Id,
			TripName: trip.Name,
			ExpiresAt: inviteLink.ExpiresAt,
			InvalidReason: null
		);
	}

	private static InviteLinkValidationResult Invalid(InviteLinkInvalidReason reason) => new(
		IsValid: false,
		TripId: null,
		TripName: null,
		ExpiresAt: null,
		InvalidReason: reason
	);

	private static string Hash(string token)
	{
		var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(token));
		return Convert.ToBase64String(bytes);
	}
}
