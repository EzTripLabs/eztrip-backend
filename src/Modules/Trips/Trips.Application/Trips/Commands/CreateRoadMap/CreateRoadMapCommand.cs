using Trips.Application.Abstractions;

namespace Trips.Application.Trips.Commands.CreateRoadMap;

public record CreateRoadMapCommand(Guid TripId, Guid RequestedBy) : ICommand<Result<Guid>>;
