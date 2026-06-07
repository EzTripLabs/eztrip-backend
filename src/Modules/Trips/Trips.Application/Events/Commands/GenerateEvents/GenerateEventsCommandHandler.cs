using MediatR;
using Microsoft.Extensions.Logging;
using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;
using Trips.Domain.Entities.Trip.Event;
using Trips.Domain.Repositories;
using Trips.Domain.Services.Trip.Event;

namespace Trips.Application.Events.Commands.GenerateEvents;

public class GenerateEventsCommandHandler : CommandHandler<GenerateEventsCommand, Guid>
{
	private const int MinEventsPerDay = 1;
	private const int MaxEventsPerDay = 3;
	private const string TypeMetadataKey = "activityType";

	private readonly IAiEventsGenerationService aiEventService;

	public GenerateEventsCommandHandler(
		ILogger logger,
		IUnitOfWork unitOfWork,
		IMediator mediator,
		IAiEventsGenerationService aiEventService
	)
		: base(logger, unitOfWork, mediator)
	{
		this.aiEventService = aiEventService;
	}

	public override async Task<Result<Guid>> Handle(
		GenerateEventsCommand request,
		CancellationToken cancellationToken
	)
	{
		var trip = await UnitOfWork.TripRepository.FindById(request.TripId);
		if (trip is null)
			return "Trip not found";

		if (request.EventsPerDay < MinEventsPerDay || request.EventsPerDay > MaxEventsPerDay)
			return $"EventsPerDay must be between {MinEventsPerDay} and {MaxEventsPerDay}";

		if (request.EventTypes is null || request.EventTypes.Count == 0)
			return "At least one event type must be provided";

		foreach (var type in request.EventTypes)
		{
			if (!AiEventTypes.IsValid(type))
				return $"Invalid event type '{type}'. Allowed types: {string.Join(", ", AiEventTypes.Allowed)}";
		}

		if (request.EndAt < request.StartAt)
			return "The range end date must be after the start date";

		if (request.StartAt.Date < trip.StartAt.Date || request.EndAt.Date > trip.EndAt.Date)
			return "The range must be within the trip start and end dates";

		var participants = await UnitOfWork.ParticipantRepository.FindSummariesByTripsIds([request.TripId]);

		var existingEvents = await UnitOfWork.EventRepository.FindByTripId(request.TripId);
		var existingSummaries = existingEvents
			.Select(e => new ExistingEventSummary(e.Name, e.StartAt, e.Address))
			.ToList();

		var promptContext = new EventPromptContext(
			Destination: trip.Destination,
			TripStartAt: trip.StartAt,
			TripEndAt: trip.EndAt,
			RangeStartAt: request.StartAt,
			RangeEndAt: request.EndAt,
			NumberOfParticipants: participants.Count(),
			EventsPerDay: request.EventsPerDay,
			EventTypes: request.EventTypes,
			ExistingEvents: existingSummaries
		);

		try
		{
			var suggestions = await aiEventService.GenerateEventsAsync(promptContext, cancellationToken);

			var validSuggestions = FilterValidSuggestions(
				suggestions,
				request,
				existingSummaries
			);

			if (validSuggestions.Count == 0)
				return "AI did not return any valid suggestions for the given criteria";

			using (var transaction = UnitOfWork.StartTransaction())
			{
				try
				{
					var unitOfWorkTx = UnitOfWork.WithTransaction(transaction);

					var events = validSuggestions.Select(s => Event.Create(
						tripId: request.TripId,
						name: s.Name,
						description: s.Description,
						address: s.Address,
						startAt: s.StartAt,
						endAt: s.EndAt,
						createdBy: request.RequestedBy,
						metadata: s.Metadata
					)).ToList();

					await unitOfWorkTx.EventRepository.BulkInsert(events);

					transaction.Commit();

					DomainEvents.AddRange(events.SelectMany(e => e.GetDomainEvents()));
					await DispatchDomainEventsAsync(cancellationToken);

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

	private List<AiEventSuggestion> FilterValidSuggestions(
		IEnumerable<AiEventSuggestion> suggestions,
		GenerateEventsCommand request,
		IReadOnlyList<ExistingEventSummary> existingEvents
	)
	{
		var allowedTypes = new HashSet<string>(request.EventTypes, StringComparer.OrdinalIgnoreCase);
		var existingNames = new HashSet<string>(
			existingEvents.Select(e => e.Name.Trim()),
			StringComparer.OrdinalIgnoreCase
		);

		var rangeStartDate = request.StartAt.Date;
		var rangeEndDate = request.EndAt.Date;
		var totalDropped = 0;

		var filtered = new List<AiEventSuggestion>();

		foreach (var suggestion in suggestions)
		{
			if (suggestion.StartAt.Date < rangeStartDate || suggestion.StartAt.Date > rangeEndDate)
			{
				totalDropped++;
				Logger.LogWarning("AI suggestion '{Name}' dropped: startAt {StartAt} outside requested range", suggestion.Name, suggestion.StartAt);
				continue;
			}

			if (suggestion.EndAt.HasValue && suggestion.EndAt.Value < suggestion.StartAt)
			{
				totalDropped++;
				Logger.LogWarning("AI suggestion '{Name}' dropped: endAt {EndAt} before startAt {StartAt}", suggestion.Name, suggestion.EndAt, suggestion.StartAt);
				continue;
			}

			if (!suggestion.Metadata.TryGetValue(TypeMetadataKey, out var typeValue) || !allowedTypes.Contains(typeValue))
			{
				totalDropped++;
				Logger.LogWarning("AI suggestion '{Name}' dropped: type '{Type}' not in allowed types", suggestion.Name, typeValue);
				continue;
			}

			if (existingNames.Contains(suggestion.Name.Trim()))
			{
				totalDropped++;
				Logger.LogWarning("AI suggestion '{Name}' dropped: duplicate of existing event", suggestion.Name);
				continue;
			}

			filtered.Add(suggestion);
		}

		var perDayCap = filtered
			.GroupBy(s => s.StartAt.Date)
			.SelectMany(g => g.OrderBy(s => s.StartAt).Take(request.EventsPerDay))
			.ToList();

		var droppedByCap = filtered.Count - perDayCap.Count;
		totalDropped += droppedByCap;

		if (droppedByCap > 0)
			Logger.LogWarning("{Count} AI suggestions dropped due to per-day cap of {Cap}", droppedByCap, request.EventsPerDay);

		if (totalDropped > 0)
			Logger.LogInformation("Filtered AI suggestions: {Kept} kept, {Dropped} dropped", perDayCap.Count, totalDropped);

		return perDayCap;
	}
}
