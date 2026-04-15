using Trips.Application.Abstractions;
using Trips.Domain.ValueObjects;

namespace Trips.Application.Participants.Queries.FindParticipantPermissions;

public sealed record FindParticipantPermissionsQuery(
	Guid TripId,
	Guid TargetParticipantId
) : IQuery<FindParticipantPermissionsQueryResponse>;

public sealed record FindParticipantPermissionsQueryResponse(
	bool IsAdmin,
	IEnumerable<Permission> Permissions
);
