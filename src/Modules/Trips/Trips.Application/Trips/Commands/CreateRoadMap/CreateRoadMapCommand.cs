using Trips.Application.Abstractions;
using RoadMap = Trips.Domain.Entities.Trip.RoadMap.RoadMap;

namespace Trips.Application.Trips.Commands.CreateRoadMap;

public record CreateRoadMapCommand(Guid TripId, Guid RequestedBy) : ICommand<Result<RoadMap>>;
