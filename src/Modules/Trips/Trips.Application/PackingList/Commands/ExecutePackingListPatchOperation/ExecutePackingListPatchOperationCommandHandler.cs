using MediatR;
using Microsoft.Extensions.Logging;
using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;
using Trips.Domain.Events.Trip.PackingList;
using Trips.Domain.Repositories;
using Trips.Domain.Services.Trip.Packing.Patch;

namespace Trips.Application.PackingList.Commands.ExecutePackingListPatchOperation;

public class ExecutePackingListPatchOperationCommandHandler
	: CommandHandler<
		ExecutePackingListPatchOperationCommand,
		ExecutePackingListPatchOperationCommandResponse
	>
{
	public ExecutePackingListPatchOperationCommandHandler(
		IUnitOfWork unitOfWork,
		IMediator mediator,
		ILogger logger
	) : base(
		logger,
		unitOfWork,
		mediator
	)
	{ }

	public override async Task<Result<ExecutePackingListPatchOperationCommandResponse>> Handle(
		ExecutePackingListPatchOperationCommand request,
		CancellationToken cancellationToken
	)
	{
		using (var transaction = UnitOfWork.StartTransaction())
		{
			try
			{
				var unitOfWorkTx = UnitOfWork.WithTransaction(transaction);

				var packingList = await unitOfWorkTx.PackingListRepository.FindPackingList(request.TripId, request.UserId);

				if (packingList is null)
				{
					packingList = Domain.Entities.Trip.PackingList.PackingList.Create(
						request.TripId,
						request.UserId
					);

					await UnitOfWork.PackingListRepository.InsertPackingList(packingList);
				}

				var service = new PackingListPatchOperationsService(
					Logger,
					unitOfWorkTx,
					packingList
				);

				var (appliedVersion, conflictHint) = await service.ApplyOperations(request.BaseVersion, request.Operations);

				transaction.Commit();

				if (!conflictHint)
				{
					DomainEvents.Add(new PackingListUpdatedDomainEvent(
						request.TripId,
						request.UserId,
						appliedVersion
					));

					await DispatchDomainEventsAsync(cancellationToken);
				}

				return Result<ExecutePackingListPatchOperationCommandResponse>.Success(
					new ExecutePackingListPatchOperationCommandResponse(appliedVersion, conflictHint)
				);
			}
			catch (Exception ex)
			{
				transaction.Rollback();

				Logger.LogError(
					ex,
					message: "Error applying packing list patch operations. Trip {TripId}, User {UserId}",
					request.TripId,
					request.UserId
				);

				throw;
			}
		}
	}
}
