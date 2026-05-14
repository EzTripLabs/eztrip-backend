using MediatR;
using Microsoft.Extensions.Logging;
using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;
using Trips.Domain.Entities.Trip.Participant;
using Trips.Domain.Entities.Trip.Permissions;
using Trips.Domain.Events.User;
using Trips.Domain.Repositories;
using Trips.Domain.Services.User.Auth;
using Trips.Domain.ValueObjects;

namespace Trips.Application.Users.Commands.DeleteAccount;

public sealed class DeleteAccountCommandHandler : CommandHandler<DeleteAccountCommand>
{
	private readonly AccountSessionService accountSessionService;

	public DeleteAccountCommandHandler(
		ILogger logger,
		IUnitOfWork unitOfWork,
		IMediator mediator,
		AccountSessionService accountSessionService
	) : base(logger, unitOfWork, mediator)
	{
		this.accountSessionService = accountSessionService;
	}

	public override async Task<Result> Handle(DeleteAccountCommand request, CancellationToken cancellationToken)
	{
		var user = await UnitOfWork.UserRepository.FindById(request.UserId);

		if (user is null || user.Active is false)
			return Result.Failure("User not found.");

		var account = await UnitOfWork.AccountRepository.FindByUserId(request.UserId);

		if (account is null || account.Active is false)
			return Result.Failure("Account not found.");

		var tripIds = await UnitOfWork.ParticipantRepository.FindAllTripsIdsByUserId(request.UserId);

		List<Domain.Entities.Trip.Trip> tripsToDelete = new();

		List<Participant> ownParticipantsToRemoveFromTheTrip = new();

		List<Participant> participantsToGiveAdmin = new();

		foreach (var tripId in tripIds)
		{
			var participant = await UnitOfWork.ParticipantRepository.FindByTripIdAndUserId(tripId, request.UserId);

			if (participant is null || !participant.Active)
				continue;

			if (participant.IsAdmin)
			{
				var allUsersIds = await UnitOfWork.ParticipantRepository.FindAllUsersIdsByTripId(tripId);

				var newAdminId = allUsersIds.FirstOrDefault(id => id != request.UserId);

				if (newAdminId != Guid.Empty)
				{
					var newAdminParticipant = await UnitOfWork.ParticipantRepository
						.FindByTripIdAndUserId(tripId, newAdminId);

					if (newAdminParticipant is not null && newAdminParticipant.Active)
					{
						participant.TransferAdminTo(newAdminParticipant);

						participantsToGiveAdmin.Add(newAdminParticipant);

						DomainEvents.AddRange(participant.GetDomainEvents());
					}
				}
				else
				{
					var trip = await UnitOfWork.TripRepository.FindById(tripId);

					if (trip is not null)
					{
						trip.MarkAsDeleted(request.UserId);

						DomainEvents.AddRange(trip.GetDomainEvents());

						tripsToDelete.Add(trip);
					}
				}
			}

			participant.RemoveFromTheTrip(request.UserId);

			DomainEvents.AddRange(participant.GetDomainEvents());

			ownParticipantsToRemoveFromTheTrip.Add(participant);
		}

		user.MarkAsDeleted();
		account.MarkAsDeleted();

		DomainEvents.Add(new AccountDeletedDomainEvent(request.UserId));

		using (var transaction = UnitOfWork.StartTransaction())
		{
			try
			{
				foreach (var tripToDelete in tripsToDelete)
				{
					await UnitOfWork.TripRepository.Update(tripToDelete);
				}

				foreach (var participantToGiveAdmin in participantsToGiveAdmin)
				{
					var adminPermissions = ParticipantPermissions.Create(
						participantToGiveAdmin.TripId,
						participantToGiveAdmin.UserId,
						DefaultPermissions.ForAdmin()
					);

					await UnitOfWork.ParticipantRepository.Update(participantToGiveAdmin);
					await UnitOfWork.ParticipantRepository.UpsertPermissions(adminPermissions);
				}

				foreach (var ownParticipantToRemoveFromTheTrip in ownParticipantsToRemoveFromTheTrip)
				{
					await UnitOfWork.ParticipantRepository.Update(ownParticipantToRemoveFromTheTrip);
				}

				await accountSessionService.RevokeAll(account.Id, transaction);

				await UnitOfWork.UserRepository.Update(user);

				await UnitOfWork.AccountRepository.Update(account);

				transaction.Commit();
			}
			catch (Exception ex)
			{
				transaction.Rollback();

				Logger.LogError(
					ex,
					"Failed to save changes for user account deletion. User: {UserId}",
					request.UserId
				);

				throw;
			}
		}

		await DispatchDomainEventsAsync(cancellationToken);

		return Result.Success();
	}
}
