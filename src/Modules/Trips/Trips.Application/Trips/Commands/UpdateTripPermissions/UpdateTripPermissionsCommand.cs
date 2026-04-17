using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;
using Trips.Domain.ValueObjects;

namespace Trips.Application.Trips.Commands.UpdateTripPermissions;

public sealed record UpdateTripPermissionsCommand(
	Guid TripId,
	IEnumerable<Permission> Permissions,
	bool ApplyToAllParticipants,
	IEnumerable<Guid> ParticipantIds
) : ICommand<Result>;
