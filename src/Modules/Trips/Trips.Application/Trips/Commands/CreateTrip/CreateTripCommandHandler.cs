using System.Security;
using MediatR;
using Microsoft.Extensions.Logging;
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

		var tripPermissions = request.Permissions.FillWithDefaults()
			.Select(p => TripPermission.Create(trip.Id, p.Module, p.Value));

		var admin = Participant.CreateAsAdmin(trip.Id, trip.CreatedBy);

		var adminPermissions = DefaultPermissions.ForAdmin().Select(p => ParticipantPermission.Create(admin.TripId, admin.UserId, p.Module, p.Value));

		using (var transaction = UnitOfWork.StartTransaction())
		{
			try
			{
				await UnitOfWork.TripRepository.Insert(trip).ConfigureAwait(false);

				await UnitOfWork.TripRepository.UpsertPermissions(tripPermissions).ConfigureAwait(false);

				await UnitOfWork.ParticipantRepository.Insert(admin).ConfigureAwait(false);

				await UnitOfWork.ParticipantRepository.UpsertPermissions(adminPermissions).ConfigureAwait(false);

				transaction.Commit();
			}
			catch (Exception ex)
			{
				transaction.Rollback();
				Logger.LogError(ex, "Failed to create a trip");
			}
		}

		return Result<Guid>.Success(trip.Id);
	}
}
