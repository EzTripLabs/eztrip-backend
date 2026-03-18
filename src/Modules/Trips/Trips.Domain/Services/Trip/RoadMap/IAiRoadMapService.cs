namespace Trips.Domain.Services.Trip.RoadMap;

public interface IAiRoadMapService
{
	Task<IEnumerable<AiRoadMapSuggestion>> GenerateRoadMapAsync(RoadMapPromptContext context, CancellationToken cancellationToken);
}

public record RoadMapPromptContext(
	string Destination,
	DateTime StartAt,
	DateTime EndAt,
	int NumberOfParticipants
);

public record AiRoadMapSuggestion(
	DateTime Date,
	string Name,
	string? Address,
	string? Description,
	string? AvgCost
);
