using System.Xml.Linq;
using MediatR;
using Microsoft.Extensions.Logging;
using Trips.Application.Abstractions;
using Trips.Domain.Entities.Trip.Event;
using Trips.Domain.Repositories;
using Trips.Domain.Services.Trip.Event;

namespace Trips.Application.Trips.Commands.GenerateEvents;

public class GenerateEventsCommandHandler : CommandHandler<GenerateEventsCommand, Guid>
{
	private readonly IAiEventService aiEventService;

	public GenerateEventsCommandHandler(
		ILogger logger,
		IUnitOfWork unitOfWork,
		IMediator mediator,
		IAiEventService aiEventService) : base(logger, unitOfWork, mediator)
	{
		this.aiEventService = aiEventService;
	}

	public override async Task<Result<Guid>> Handle(
		GenerateEventsCommand request,
		CancellationToken cancellationToken)
	{
		var trip = await UnitOfWork.TripRepository.FindById(request.TripId);
		if (trip is null)
			return "Trip not found";

		var participants = await UnitOfWork.ParticipantRepository.FindSummariesByTripsIds([request.TripId]);

		var promptContext = new EventPromptContext(
			trip.Destination,
			trip.StartAt,
			trip.EndAt,
			participants.Count()
		);

		try
		{
			var suggestions = await aiEventService.GenerateEventsAsync(promptContext, cancellationToken);

			using (var transaction = UnitOfWork.StartTransaction())
			{
				try
				{
					var unitOfWorkTx = UnitOfWork.WithTransaction(transaction);

					await unitOfWorkTx.EventRepository.DeleteByTripId(request.TripId);

					var events = suggestions.Select(s => Event.Create(
						tripId: request.TripId,
						name: s.Name,
						description: s.Description,
						address: s.Address,
						startAt: s.Date,
						endAt: null,
						createdBy: request.RequestedBy,
						metadata: new Dictionary<string, string>()
					//locationDetails: s.LocationDetails
					));

					await unitOfWorkTx.EventRepository.BulkInsert(events);

					transaction.Commit();

					return Result<Guid>.Success(request.TripId);
				}
				catch (Exception ex)
				{
					transaction.Rollback();
					Logger.LogError(ex, "Failed to generate events for trip {TripId}, requested by {UserId}", request.TripId, request.RequestedBy);
					throw;
				}
			}
		}
		catch (Exception ex) when (ex.Message.Contains("temporarily unavailable"))
		{
			return ex.Message;
		}
	}
}
