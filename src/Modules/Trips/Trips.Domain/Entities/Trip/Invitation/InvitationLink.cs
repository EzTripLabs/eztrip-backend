using Trips.Domain.Primitives;

namespace Trips.Domain.Entities.Trip.Invitation;

public sealed class InvitationLink : Entity
{
	public Guid Id { get; private set; }
	public Guid TripId { get; private set; }
	public string? TokenHash { get; private set; }
	public DateTime ExpiresAt { get; private set; }
	public bool Revoked { get; private set; }
	public Guid CreatedBy { get; private set; }
	public DateTime CreatedAt { get; private set; }

	private InvitationLink() { }

	public InvitationLink(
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

	public static InvitationLink Create(Guid tripId, DateTime expiresAt, Guid createdBy)
	{
		var invitationLink = new InvitationLink()
		{
			Id = Guid.CreateVersion7(),
			TripId = tripId,
			TokenHash = null,
			ExpiresAt = expiresAt,
			Revoked = false,
			CreatedBy = createdBy,
			CreatedAt = DateTime.UtcNow
		};

		return invitationLink;
	}

	public void SetTokenHash(string tokenHash)
		=> TokenHash = tokenHash;

	public bool IsValid(DateTime now)
		=> !Revoked && ExpiresAt > now;

	public void Revoke() => Revoked = true;
}
