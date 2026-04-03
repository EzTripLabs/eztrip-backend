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
	DateTime StartAt,
	DateTime EndAt,
	int NumberOfParticipants
);

public record AiEventSuggestion(
	DateTime StartAt,
	DateTime? EndAt,
	string Name,
	string? Address,
	string? Description,
	Dictionary<string, string> Metadata
);
