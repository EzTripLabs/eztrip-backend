using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;
using Trips.Domain.ValueObjects;

namespace Trips.Application.Trips.Commands.CreateTrip;

public record CreateTripCommand(
	Guid UserId,
	string Name,
	string Destination,
	DateTime StartAt,
	DateTime EndAt,
	IEnumerable<Permission> Permissions
) : ICommand<Result<Guid>>;
