using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;
using Trips.Domain.ValueObjects;

namespace Trips.Application.Participants.Commands.UpdatePermissions;

public sealed record UpdatePermissionsCommand(
	Guid TripId,
	Guid UserId,
	IEnumerable<Permission> Permissions
) : ICommand<Result>;
