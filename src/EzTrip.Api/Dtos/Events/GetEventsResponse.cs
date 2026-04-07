using Trips.Domain.Aggregates.Trip.Event;

namespace EzTrip.Api.Dtos.Events;

public sealed record GetEventsResponse(IEnumerable<EventSummary> Events);
