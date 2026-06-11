using Trips.Application.Abstractions;
using Trips.Domain.Aggregates.Trip.Event;

namespace Trips.Application.Events.Queries.GetEventDetails;

public record GetEventDetailsQuery(Guid TripId, Guid EventId, Guid RequesterUserId) : IQuery<EventSummary?>;
