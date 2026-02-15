using Trips.Application.Abstractions;
using Trips.Domain.Aggregates.Trip;

namespace Trips.Application.Trips.Queries.GetTrips;

public record GetTripsQuery(Guid UserId) : IQuery<IEnumerable<TripSummary>>;
