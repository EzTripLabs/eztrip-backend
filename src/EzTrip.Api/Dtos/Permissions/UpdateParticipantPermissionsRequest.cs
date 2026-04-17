using Trips.Domain.ValueObjects;

namespace EzTrip.Api.Dtos.Permissions;

public sealed record UpdateParticipantPermissionsRequest(IEnumerable<Permission> Permissions);
