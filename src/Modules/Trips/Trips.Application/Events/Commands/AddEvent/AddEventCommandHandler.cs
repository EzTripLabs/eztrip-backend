using MediatR;
using Microsoft.Extensions.Logging;
using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;
using Trips.Domain.Entities.Trip.Event;
using Trips.Domain.Repositories;

namespace Trips.Application.Events.Commands.AddEvent;

public class AddEventCommandHandler : CommandHandler<AddEventCommand, Guid>
{
	public AddEventCommandHandler(
		ILogger logger,
		IUnitOfWork unitOfWork,
		IMediator mediator) : base(logger, unitOfWork, mediator) { }

	public override async Task<Result<Guid>> Handle(
		AddEventCommand request,
		CancellationToken cancellationToken)
	{
		var trip = await UnitOfWork.TripRepository.FindById(request.TripId);
		if (trip is null)
			return "Trip not found";

		if (request.StartAt.Date < trip.StartAt.Date || request.StartAt.Date > trip.EndAt.Date)
			return "The event date must be between the trip start and end dates";

		if (request.EndAt.HasValue && request.EndAt.Value < request.StartAt)
			return "The event end time must be after the start time";

		if (request.ParticipantIds is { Count: > 0 })
		{
			foreach (var userId in request.ParticipantIds)
			{
				var isParticipant = await UnitOfWork.ParticipantRepository.IsParticipant(request.TripId, userId);
				if (!isParticipant)
					return $"User {userId} is not a participant of this trip";
			}
		}

		var metadata = new Dictionary<string, string>()
		{
			["avgCost"] = request.AvgCost ?? string.Empty,
			["activityType"] = request.ActivityType ?? string.Empty
		};

		var ev = Event.Create(
			request.TripId,
			request.Name,
			request.Description,
			request.Address,
			request.StartAt,
			request.EndAt,
			metadata,
			request.CreatedBy
		);

		using (var transaction = UnitOfWork.StartTransaction())
		{
			try
			{
				var unitOfWorkTx = UnitOfWork.WithTransaction(transaction);

				await unitOfWorkTx.EventRepository.Insert(ev);

				if (request.ParticipantIds is { Count: > 0 })
					await UnitOfWork.EventParticipantRepository.BulkInsert(ev.Id, request.ParticipantIds);

				transaction.Commit();
			}
			catch (Exception ex)
			{
				transaction.Rollback();

				Logger.LogError(ex, "Failed to save event and participants. TripId: {TripId}", request.TripId);

				throw;
			}
		}

		DomainEvents.AddRange(ev.GetDomainEvents());
		await DispatchDomainEventsAsync(cancellationToken);

		return Result<Guid>.Success(ev.Id);
	}
}
