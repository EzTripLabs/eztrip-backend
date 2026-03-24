using Trips.Application.Abstractions;

namespace Trips.Application.Trips.Queries.GetEventsByTripId;

public record GetEventsByTripIdQuery(Guid TripId) : IQuery<IEnumerable<EventWithParticipants>>;
