namespace EzTrip.Api.Dtos.Events;

public record GenerateEventsRequest(
	DateTime StartAt,
	DateTime EndAt,
	int EventsPerDay,
	IEnumerable<string> EventTypes
);
