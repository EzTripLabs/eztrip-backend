using MediatR;
using Microsoft.Extensions.Logging;
using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;
using Trips.Domain.Entities.Trip.Invitation;
using Trips.Domain.Repositories;

namespace Trips.Application.AccessRequests.Commands.RejectAccessRequest;

public sealed class RejectAccessRequestCommandHandler : CommandHandler<RejectAccessRequestCommand>
{
	public RejectAccessRequestCommandHandler(ILogger logger, IUnitOfWork unitOfWork, IMediator mediator)
		: base(logger, unitOfWork, mediator) { }

	public async override Task<Result> Handle(RejectAccessRequestCommand request, CancellationToken cancellationToken)
	{
		var accessRequest = await UnitOfWork.AccessRequestRepository.FindById(request.AccessRequestId);

		if (accessRequest is null)
			return "Access request not found.";

		if (accessRequest.Status is not AccessRequestStatus.Pending)
			return "The access request is no longer pending.";

		accessRequest.Reject(request.ReviewerId);

		try
		{
			await UnitOfWork.AccessRequestRepository.Update(accessRequest);
		}
		catch (Exception ex)
		{
			Logger.LogError(
				ex,
				"Failed to reject access request. AccessRequestId=({Id}) TripId=({TripId}) RequesterId=({RequesterId})",
				accessRequest.Id, accessRequest.TripId, accessRequest.RequesterId
			);

			throw;
		}

		DomainEvents.AddRange(accessRequest.GetDomainEvents());

		await DispatchDomainEventsAsync(cancellationToken);

		return Result.Success();
	}
}
