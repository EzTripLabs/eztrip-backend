using MediatR;
using Microsoft.Extensions.Logging;
using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;
using Trips.Domain.Entities.Trip.Invitation;
using Trips.Domain.Repositories;
using Trips.Domain.Services.Trip.Participants;

namespace Trips.Application.AccessRequests.Commands.AcceptAccessRequest;

public sealed class AcceptAccessRequestCommandHandler : CommandHandler<AcceptAccessRequestCommand>
{
	public AcceptAccessRequestCommandHandler(ILogger logger, IUnitOfWork unitOfWork, IMediator mediator)
		: base(logger, unitOfWork, mediator) { }

	public async override Task<Result> Handle(AcceptAccessRequestCommand request, CancellationToken cancellationToken)
	{
		var accessRequest = await UnitOfWork.AccessRequestRepository.FindById(request.AccessRequestId);

		if (accessRequest is null)
			return "Access request not found.";

		if (accessRequest.Status is not AccessRequestStatus.Pending)
			return "The access request is no longer pending.";

		accessRequest.Accept(request.ReviewerId);

		using (var transaction = UnitOfWork.StartTransaction())
		{
			try
			{
				var unitOfWorkTx = UnitOfWork.WithTransaction(transaction);

				await unitOfWorkTx.AccessRequestRepository.Update(accessRequest);

				var participantsManager = new ParticipantsManager(Logger, unitOfWorkTx);

				await participantsManager.AddParticipant(accessRequest.TripId, accessRequest.RequesterId);

				DomainEvents.AddRange(participantsManager.GetDomainEvents());

				transaction.Commit();
			}
			catch (Exception ex)
			{
				transaction.Rollback();

				Logger.LogError(
					ex,
					"Failed to accept access request. AccessRequestId=({Id}) TripId=({TripId}) RequesterId=({RequesterId})",
					accessRequest.Id, accessRequest.TripId, accessRequest.RequesterId
				);

				throw;
			}
		}

		DomainEvents.AddRange(accessRequest.GetDomainEvents());

		await DispatchDomainEventsAsync(cancellationToken);

		return Result.Success();
	}
}
