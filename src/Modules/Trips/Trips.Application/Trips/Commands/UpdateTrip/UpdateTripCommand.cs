using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;

namespace Trips.Application.Trips.Commands.UpdateTrip;

public sealed record UpdateTripCommand(
	Guid TripId,
	string Name,
	string Destination,
	DateTime StartAt,
	DateTime EndAt
) : ICommand<Result>;
