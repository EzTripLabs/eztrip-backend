using Trips.Application.Abstractions;
using Trips.Domain.Repositories;
using Trips.Domain.ValueObjects;

namespace Trips.Application.Participants.Queries.FindParticipantPermissions;

public sealed class FindParticipantPermissionsQueryHandler : IQueryHandler<FindParticipantPermissionsQuery, FindParticipantPermissionsQueryResponse>
{
	private readonly IUnitOfWork unitOfWork;

	public FindParticipantPermissionsQueryHandler(IUnitOfWork unitOfWork)
	{
		this.unitOfWork = unitOfWork;
	}

	public async Task<FindParticipantPermissionsQueryResponse> Handle(FindParticipantPermissionsQuery request, CancellationToken cancellationToken)
	{
		var targetParticipant = await unitOfWork.ParticipantRepository.FindByTripIdAndUserId(
			request.TripId,
			request.TargetParticipantId
		);

		if (targetParticipant is null or { Active: false })
			return null;

		var permissions = targetParticipant.IsAdmin
			? DefaultPermissions.ForAdmin()
			: await unitOfWork.ParticipantRepository.FindPermissions(
				request.TripId,
				request.TargetParticipantId
			);

		return new FindParticipantPermissionsQueryResponse(
			IsAdmin: targetParticipant.IsAdmin,
			Permissions: permissions.FillWithDefaults()
		);
	}
}
