using Trips.Domain.Aggregates.Trip;

namespace EzTrip.Api.Dtos.Trips;

public sealed record GetTripsResponse(IEnumerable<TripSummary> Trips);
