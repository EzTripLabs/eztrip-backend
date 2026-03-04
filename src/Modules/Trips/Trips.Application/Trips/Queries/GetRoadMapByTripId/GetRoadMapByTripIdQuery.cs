using Trips.Application.Abstractions;
using RoadMap = Trips.Domain.Entities.Trip.RoadMap.RoadMap;

public record GetRoadMapByTripIdQuery(Guid TripId) : IQuery<RoadMap>;
