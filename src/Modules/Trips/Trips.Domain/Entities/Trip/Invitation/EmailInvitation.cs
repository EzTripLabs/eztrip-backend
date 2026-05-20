using Trips.Domain.Events.Trip.Invitation.EmailInvitation;
using Trips.Domain.Primitives;

namespace Trips.Domain.Entities.Trip.Invitation;

public class EmailInvitation : Entity
{
	public Guid Id { get; private set; }
	public Guid TripId { get; private set; }
	public Guid InviterId { get; private set; }
	public string Email { get; private set; }
	public string TokenHash { get; private set; }
	public DateTime? AcceptedAt { get; private set; }
	public DateTime? RevokedAt { get; private set; }
	public DateTime ExpiresAt { get; private set; }
	public DateTime CreatedAt { get; private set; }

	private EmailInvitation() { }

	public EmailInvitation(
		Guid id,
		Guid tripId,
		Guid inviterId,
		string email,
		string tokenHash,
		DateTime? acceptedAt,
		DateTime? revokedAt,
		DateTime expiresAt,
		DateTime createdAt)
	{
		Id = id;
		TripId = tripId;
		InviterId = inviterId;
		Email = email;
		TokenHash = tokenHash;
		AcceptedAt = acceptedAt;
		RevokedAt = revokedAt;
		ExpiresAt = expiresAt;
		CreatedAt = createdAt;
	}

	public static EmailInvitation Create(
		Guid tripId,
		Guid inviterId,
		string email,
		DateTime expiresAt)
	{
		var invitation = new EmailInvitation()
		{
			Id = Guid.CreateVersion7(),
			TripId = tripId,
			InviterId = inviterId,
			Email = email,
			TokenHash = null,
			AcceptedAt = null,
			RevokedAt = null,
			ExpiresAt = expiresAt,
			CreatedAt = DateTime.UtcNow
		};

		invitation.RaiseDomainEvent(new EmailInvitationCreatedDomainEvent(
			invitation.Id, invitation.TripId, invitation.Email, invitation.ExpiresAt));

		return invitation;
	}

	public void SetTokenHash(string tokenHash)
		=> TokenHash = tokenHash;

	public bool IsPending()
	{
		return !AcceptedAt.HasValue && !RevokedAt.HasValue && ExpiresAt > DateTime.UtcNow;
	}

	public void Accept()
	{
		if (AcceptedAt.HasValue)
			return;

		AcceptedAt = DateTime.UtcNow;

		RaiseDomainEvent(new EmailInvitationAcceptedDomainEvent(Id, TripId, Email));
	}

	public void Revoke()
	{
		if (RevokedAt.HasValue)
			return;

		RevokedAt = DateTime.UtcNow;

		RaiseDomainEvent(new EmailInvitationRevokedDomainEvent(Id, TripId, Email));
	}
}
