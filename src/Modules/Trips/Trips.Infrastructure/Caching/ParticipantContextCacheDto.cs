using Trips.Domain.ValueObjects;

namespace Trips.Infrastructure.Caching;

public sealed record ParticipantContextCacheDto(
	Guid TripId,
	Guid UserId,
	bool IsAdmin,
	IEnumerable<Permission> Permissions
);
