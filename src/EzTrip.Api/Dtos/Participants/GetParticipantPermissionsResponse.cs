using Trips.Domain.ValueObjects;

namespace EzTrip.Api.Dtos.Participants;

public sealed record GetParticipantPermissionsResponse(
	bool IsAdmin,
	IEnumerable<Permission> Permissions
);
