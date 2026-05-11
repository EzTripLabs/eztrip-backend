using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;

namespace Trips.Application.Trips.Commands.DeleteTrip;

public sealed record DeleteTripCommand(
	Guid TripId,
	Guid RequesterUserId
) : ICommand<Result>;
