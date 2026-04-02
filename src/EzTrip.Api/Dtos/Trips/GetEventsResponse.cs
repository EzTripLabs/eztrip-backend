using Trips.Domain.Aggregates.Trip.Event;

namespace EzTrip.Api.Dtos.Trips;

public class GetEventsResponse
{
	public IEnumerable<EventSummary> Events { get; }

	public GetEventsResponse(IEnumerable<EventSummary> events)
	{
		Events = events;
	}
}
