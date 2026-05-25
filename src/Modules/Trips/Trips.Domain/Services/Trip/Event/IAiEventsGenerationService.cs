namespace Trips.Domain.Services.Trip.Event;

public interface IAiEventsGenerationService
{
	public Task<IEnumerable<AiEventSuggestion>> GenerateEventsAsync(
		EventPromptContext context,
		CancellationToken cancellationToken
	);
}

public record EventPromptContext(
	string Destination,
	DateTime TripStartAt,
	DateTime TripEndAt,
	DateTime RangeStartAt,
	DateTime RangeEndAt,
	int NumberOfParticipants,
	int EventsPerDay,
	IReadOnlyList<string> EventTypes,
	IReadOnlyList<ExistingEventSummary> ExistingEvents
);

public record ExistingEventSummary(
	string Name,
	DateTime StartAt,
	string? Address
);

public record AiEventSuggestion(
	DateTime StartAt,
	DateTime? EndAt,
	string Name,
	string? Address,
	string? Description,
	Dictionary<string, string> Metadata
);
