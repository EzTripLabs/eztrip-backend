using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;
using Trips.Domain.Repositories;

namespace Trips.Application.Invitations.Queries.GetEmailInvitations;

public sealed record EmailInvitationItemResponse(
	Guid Id,
	string Email,
	DateTime ExpiresAt,
	DateTime CreatedAt
);

public sealed class GetEmailInvitationsQueryHandler
	: IQueryHandler<GetEmailInvitationsQuery, Result<IEnumerable<EmailInvitationItemResponse>>>
{
	private readonly IUnitOfWork unitOfWork;

	public GetEmailInvitationsQueryHandler(IUnitOfWork unitOfWork)
	{
		this.unitOfWork = unitOfWork;
	}

	public async Task<Result<IEnumerable<EmailInvitationItemResponse>>> Handle(
		GetEmailInvitationsQuery request,
		CancellationToken cancellationToken)
	{
		var trip = await unitOfWork.TripRepository.FindById(request.TripId);

		if (trip is null)
			return "Trip not found";

		var invitations = await unitOfWork.EmailInvitationRepository
			.FindPendingByTripId(request.TripId);

		var response = invitations.Select(i => new EmailInvitationItemResponse(
			i.Id,
			i.Email,
			i.ExpiresAt,
			i.CreatedAt
		));

		return Result<IEnumerable<EmailInvitationItemResponse>>.Success(response);
	}
}
