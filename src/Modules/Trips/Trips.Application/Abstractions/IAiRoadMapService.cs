namespace Trips.Application.Abstractions;

public interface IAiRoadMapService
{
	Task<string> GenerateRoadMapAsync(RoadMapPromptContext context, CancellationToken cancellationToken);
}

public record RoadMapPromptContext(
	string Destination,
	DateTime StartAt,
	DateTime EndAt,
	int NumberOfParticipants
);
