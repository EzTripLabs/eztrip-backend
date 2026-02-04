using MediatR;
using Microsoft.Extensions.Logging;
using Trips.Application.Abstractions;
using Trips.Domain.Entities.Trip.Invitation;
using Trips.Domain.Repositories;

namespace Trips.Application.Invitations.Commands.RequestAccess;

public class RequestAccessCommandHandler : CommandHandler<RequestAccessCommand>
{
	public RequestAccessCommandHandler(ILogger logger, IUnitOfWork unitOfWork, IMediator mediator)
		: base(logger, unitOfWork, mediator) { }

	public async override Task<Result> Handle(RequestAccessCommand request, CancellationToken cancellationToken)
	{
		var accessRequest = AccessRequest.RequestAccess(request.InvitationLink, request.RequesterId);

		var alreadyExist = await UnitOfWork.AccessRequestRepository.AlreadyExist(
			request.InvitationLink.TripId,
			request.InvitationLink.Id,
			request.RequesterId
		);

		if (alreadyExist)
			return Result.Success();

		await UnitOfWork.AccessRequestRepository.Insert(accessRequest);

		DomainEvents.AddRange(accessRequest.GetDomainEvents());

		await DispatchDomainEventsAsync(cancellationToken);

		return Result.Success();
	}
}
