using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;

namespace Trips.Application.Events.Commands.GenerateEvents;

public record GenerateEventsCommand(
	Guid TripId,
	Guid RequestedBy,
	DateTime StartAt,
	DateTime EndAt,
	int EventsPerDay,
	IReadOnlyList<string> EventTypes
) : ICommand<Result<Guid>>;
