using MediatR;
using Microsoft.Extensions.Logging;
using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;
using Trips.Domain.Entities.Trip.Permissions;
using Trips.Domain.Events.Trip.Participant;
using Trips.Domain.Repositories;
using Trips.Domain.ValueObjects;

namespace Trips.Application.Trips.Commands.UpdateTripPermissions;

public sealed class UpdateTripPermissionsCommandHandler : CommandHandler<UpdateTripPermissionsCommand>
{
	public UpdateTripPermissionsCommandHandler(
		ILogger<UpdateTripPermissionsCommandHandler> logger,
		IUnitOfWork unitOfWork,
		IMediator mediator
	) : base(logger, unitOfWork, mediator) { }

	public async override Task<Result> Handle(UpdateTripPermissionsCommand request, CancellationToken cancellationToken)
	{
		var permissions = request.Permissions.FillWithDefaults();

		var targetParticipantIds = request.ApplyToAllParticipants
			? await UnitOfWork.ParticipantRepository.FindAllUsersIdsByTripId(request.TripId)
			: request.ParticipantIds?.Distinct() ?? [];

		using (var transaction = UnitOfWork.StartTransaction())
		{
			try
			{
				var unitOfWorkTx = UnitOfWork.WithTransaction(transaction);

				await unitOfWorkTx.TripRepository.UpsertPermissions(
					TripPermissions.Create(request.TripId, permissions)
				);

				foreach (var participantId in targetParticipantIds)
				{
					var participant = await unitOfWorkTx.ParticipantRepository
						.FindByTripIdAndUserId(request.TripId, participantId);

					if (participant is null || participant.IsAdmin)
						continue;

					await unitOfWorkTx.ParticipantRepository.UpsertPermissions(
						ParticipantPermissions.Create(
							request.TripId,
							participantId,
							permissions
						)
					);

					DomainEvents.Add(new ParticipantPermissionsUpdatedDomainEvent(
						request.TripId,
						participantId,
						permissions
					));
				}

				transaction.Commit();
			}
			catch (Exception ex)
			{
				transaction.Rollback();

				Logger.LogError(
					ex,
					message: "Failed to update trip permissions. TripId {TripId}",
					request.TripId
				);

				throw;
			}
		}

		await DispatchDomainEventsAsync(cancellationToken);

		return Result.Success();
	}
}
