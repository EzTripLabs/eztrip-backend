using Trips.Application.Abstractions;
using Trips.Domain.Entities.Trip.RoadMap;

namespace Trips.Application.Trips.Queries.GetRoadMapByTripId;

public record GetRoadMapByTripIdQuery(Guid TripId) : IQuery<IEnumerable<RoadMap>>;
