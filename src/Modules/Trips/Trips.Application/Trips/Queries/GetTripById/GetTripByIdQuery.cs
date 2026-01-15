using Trips.Application.Abstractions;
using Trips.Domain.Entities.Trip;

namespace Trips.Application.Trips.Queries.GetTripById;

public record GetTripByIdQuery(Guid UserId, Guid TripId) : IQuery<TripSummary>;
