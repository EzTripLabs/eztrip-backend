using Trips.Application.Abstractions;
using Trips.Domain.Aggregates.RoadMap;

namespace Trips.Application.Trips.Queries.GetRoadMapByTripId;

public record GetRoadMapByTripIdQuery(Guid TripId) : IQuery<RoadMapDetails>;
