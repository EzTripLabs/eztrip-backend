using Trips.Application.Abstractions;

namespace Trips.Application.Events.Queries.GetEventDetails;

public record GetEventDetailsQuery(Guid TripId, Guid EventId, Guid RequesterUserId) : IQuery<EventDetailsResult?>;
