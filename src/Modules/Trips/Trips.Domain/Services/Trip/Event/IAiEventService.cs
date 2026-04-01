namespace Trips.Domain.Services.Trip.Event;

public interface IAiEventService
{
	Task<IEnumerable<AiEventSuggestion>> GenerateEventsAsync(EventPromptContext context, CancellationToken cancellationToken);
}

public record EventPromptContext(
	string Destination,
	DateTime StartAt,
	DateTime EndAt,
	int NumberOfParticipants
);

public record AiEventSuggestion(
	DateTime Date,
	string Name,
	string? Address,
	string? Description,
	string? LocationDetails
);
