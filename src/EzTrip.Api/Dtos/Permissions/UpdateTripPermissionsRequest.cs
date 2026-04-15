using Trips.Domain.ValueObjects;

namespace EzTrip.Api.Dtos.Permissions;

public sealed record UpdateTripPermissionsRequest(
	IEnumerable<Permission> Permissions,
	bool ApplyToAllParticipants,
	IEnumerable<Guid> ParticipantIds
);
