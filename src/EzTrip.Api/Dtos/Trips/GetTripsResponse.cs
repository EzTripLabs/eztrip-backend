using Trips.Domain.Entities.Trip;

namespace EzTrip.Api.Dtos.Trips;

public sealed record GetTripsResponse(IEnumerable<TripSummary> Trips);
