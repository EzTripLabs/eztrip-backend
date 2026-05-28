using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;
using Trips.Domain.Repositories;
using Trips.Domain.Services.Trip.Invitations;
using Trips.Domain.Services.User.Auth;

namespace Trips.Application.Invitations.Queries.ValidateEmailInvitation;

public sealed class ValidateEmailInvitationQueryHandler : IQueryHandler<ValidateEmailInvitationQuery, Result<ValidateEmailInvitationResult>>
{
	private readonly IUnitOfWork unitOfWork;
	private readonly TokenService tokenService;

	public ValidateEmailInvitationQueryHandler(
		IUnitOfWork unitOfWork,
		TokenService tokenService)
	{
		this.unitOfWork = unitOfWork;
		this.tokenService = tokenService;
	}

	public async Task<Result<ValidateEmailInvitationResult>> Handle(
		ValidateEmailInvitationQuery request,
		CancellationToken cancellationToken)
	{
		var tokenHash = InvitationGenerator.Hash(request.Token);

		var invitation = await unitOfWork.EmailInvitationRepository.FindByTokenHash(tokenHash);

		if (invitation is null)
			return "Invitation not found.";

		var trip = await unitOfWork.TripRepository.FindById(invitation.TripId);

		if (trip is null)
			return "Trip not found.";

		return Result<ValidateEmailInvitationResult>.Success(new ValidateEmailInvitationResult(
			trip,
			invitation.Email,
			invitation.AcceptedAt.HasValue,
			invitation.ExpiresAt <= DateTime.UtcNow
		));
	}
}
