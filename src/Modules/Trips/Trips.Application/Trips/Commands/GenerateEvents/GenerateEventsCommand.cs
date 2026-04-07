using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;

namespace Trips.Application.Trips.Commands.GenerateEvents;

public record GenerateEventsCommand(Guid TripId, Guid RequestedBy) : ICommand<Result<Guid>>;
