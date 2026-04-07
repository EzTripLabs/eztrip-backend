using Trips.Application.Abstractions;
using Trips.Domain.Aggregates.Trip.Event;

namespace Trips.Application.Trips.Queries.GetEventsByTripId;

public record GetEventsByTripIdQuery(Guid TripId) : IQuery<IEnumerable<EventSummary>>;
