using Trips.Application.Abstractions;
using Trips.Domain.Aggregates.Trip;

namespace Trips.Application.Trips.Queries.GetTripById;

public record GetTripByIdQuery(Guid TripId) : IQuery<TripSummary>;
