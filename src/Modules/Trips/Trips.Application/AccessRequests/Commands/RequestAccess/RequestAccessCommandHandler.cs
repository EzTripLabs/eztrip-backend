using MediatR;
using Microsoft.Extensions.Logging;
using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;
using Trips.Domain.Entities.Trip.Invitation;
using Trips.Domain.Repositories;

namespace Trips.Application.AccessRequests.Commands.RequestAccess;

public class RequestAccessCommandHandler : CommandHandler<RequestAccessCommand, Guid>
{
	public RequestAccessCommandHandler(ILogger logger, IUnitOfWork unitOfWork, IMediator mediator)
		: base(logger, unitOfWork, mediator) { }

	public async override Task<Result<Guid>> Handle(RequestAccessCommand request, CancellationToken cancellationToken)
	{
		var isParticipant = await UnitOfWork.ParticipantRepository.IsParticipant(
			request.InvitationLink.TripId,
			request.RequesterId
		);

		if (isParticipant)
			return "You're already part of this trip";

		var existingAccessRequestId = await UnitOfWork.AccessRequestRepository.AlreadyExist(
			request.InvitationLink.TripId,
			request.RequesterId
		);

		if (existingAccessRequestId != Guid.Empty)
			return Result<Guid>.Success(existingAccessRequestId);

		var accessRequest = AccessRequest.RequestAccess(request.InvitationLink, request.RequesterId);

		await UnitOfWork.AccessRequestRepository.Insert(accessRequest);

		DomainEvents.AddRange(accessRequest.GetDomainEvents());

		await DispatchDomainEventsAsync(cancellationToken);

		return Result<Guid>.Success(accessRequest.Id);
	}
}
