using System.Collections.Generic;
using MediatR;
using Microsoft.Extensions.Logging;
using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;
using Trips.Domain.Entities.Trip;
using Trips.Domain.Entities.Trip.Participant;
using Trips.Domain.Entities.Trip.Permissions;
using Trips.Domain.Repositories;
using Trips.Domain.ValueObjects;

namespace Trips.Application.Trips.Commands.CreateTrip;

public class CreateTripCommandHandler : CommandHandler<CreateTripCommand, Guid>
{
	public CreateTripCommandHandler(ILogger logger, IUnitOfWork unitOfWork, IMediator mediator)
		: base(logger, unitOfWork, mediator) { }

	public async override Task<Result<Guid>> Handle(CreateTripCommand request, CancellationToken cancellationToken)
	{
		var trip = Trip.Create(
			name: request.Name,
			destination: request.Destination,
			startAt: request.StartAt,
			endAt: request.EndAt,
			userId: request.UserId
		);

		var tripPermissions = TripPermissions.Create(trip.Id, request.Permissions);

		var admin = Participant.CreateAsAdmin(trip.Id, trip.CreatedBy);

		var adminPermissions = ParticipantPermissions.Create(admin.TripId, admin.UserId, DefaultPermissions.ForAdmin());

		using (var transaction = UnitOfWork.StartTransaction())
		{
			try
			{
				var unitOfWorkTx = UnitOfWork.WithTransaction(transaction);

				await unitOfWorkTx.TripRepository.Insert(trip).ConfigureAwait(false);

				await unitOfWorkTx.TripRepository.UpsertPermissions(tripPermissions).ConfigureAwait(false);

				await unitOfWorkTx.ParticipantRepository.Insert(admin).ConfigureAwait(false);

				await unitOfWorkTx.ParticipantRepository.UpsertPermissions(adminPermissions).ConfigureAwait(false);

				transaction.Commit();
			}
			catch (Exception ex)
			{
				transaction.Rollback();

				Logger.LogError(ex, "Failed to create a trip");

				return Result.Failure(new Error("Failed to create a trip"));
			}
		}

		DomainEvents.AddRange(admin.GetDomainEvents());

		await DispatchDomainEventsAsync(cancellationToken);

		return Result<Guid>.Success(trip.Id);
	}
}
