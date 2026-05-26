using Trips.Domain.ValueObjects;

namespace Trips.Infrastructure.Caching;

public sealed class ParticipantContextCacheDto
{
	public Guid TripId { get; init; }
	public Guid UserId { get; init; }
	public bool IsAdmin { get; init; }
	public List<Permission> Permissions { get; init; } = [];
}
