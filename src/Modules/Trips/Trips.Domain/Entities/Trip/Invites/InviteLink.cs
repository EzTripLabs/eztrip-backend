using Trips.Domain.Primitives;

namespace Trips.Domain.Entities.Trip.Invites;

public sealed class InviteLink : Entity
{
	public Guid Id { get; private set; }
	public Guid TripId { get; private set; }
	public string? TokenHash { get; private set; }
	public DateTime ExpiresAt { get; private set; }
	public bool Revoked { get; private set; }
	public Guid CreatedBy { get; private set; }
	public DateTime CreatedAt { get; private set; }

	private InviteLink() { }

	public InviteLink(
		Guid id,
		Guid tripId,
		string? tokenHash,
		DateTime expiresAt,
		bool revoked,
		Guid createdBy,
		DateTime createdAt
	)
	{
		Id = id;
		TripId = tripId;
		TokenHash = tokenHash;
		ExpiresAt = expiresAt;
		Revoked = revoked;
		CreatedBy = createdBy;
		CreatedAt = createdAt;
	}

	public static InviteLink Create(Guid tripId, DateTime expiresAt, Guid createdBy)
	{
		var inviteLink = new InviteLink()
		{
			Id = Guid.NewGuid(),
			TripId = tripId,
			TokenHash = null,
			ExpiresAt = expiresAt,
			Revoked = false,
			CreatedBy = createdBy,
			CreatedAt = DateTime.UtcNow
		};

		return inviteLink;
	}

	public void SetTokenHash(string tokenHash)
		=> TokenHash = tokenHash;

	public bool IsValid(DateTime now)
		=> !Revoked && ExpiresAt > now;

	public void Revoke() => Revoked = true;
}
