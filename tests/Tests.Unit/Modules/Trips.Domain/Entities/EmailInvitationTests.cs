using Trips.Domain.Entities.Trip.Invitation;

namespace Tests.Unit.Modules.Trips.Domain.Entities;

public class EmailInvitationTests
{
	[Fact]
	public void Create_ShouldSetProperties()
	{
		var tripId = Guid.NewGuid();
		var inviterId = Guid.NewGuid();
		var email = "user@test.com";
		var tokenHash = "hashed-token";
		var expiresAt = DateTime.UtcNow.AddDays(7);

		var invitation = EmailInvitation.Create(tripId, inviterId, email, tokenHash, expiresAt);

		Assert.NotEqual(Guid.Empty, invitation.Id);
		Assert.Equal(tripId, invitation.TripId);
		Assert.Equal(inviterId, invitation.InviterId);
		Assert.Equal(email, invitation.Email);
		Assert.Equal(tokenHash, invitation.TokenHash);
		Assert.Null(invitation.AcceptedAt);
		Assert.Equal(expiresAt, invitation.ExpiresAt);
		Assert.True(invitation.CreatedAt <= DateTime.UtcNow);
	}

	[Fact]
	public void Create_ShouldGenerateVersion7Id()
	{
		var invitation = EmailInvitation.Create(
			Guid.NewGuid(), Guid.NewGuid(), "user@test.com", "hash", DateTime.UtcNow.AddDays(1));

		var idBytes = invitation.Id.ToByteArray();
		var version = (idBytes[7] >> 4) & 0x0F;

		Assert.Equal(7, version);
	}

	[Fact]
	public void IsValid_ShouldReturnTrue_WhenNotAcceptedAndNotExpired()
	{
		var invitation = EmailInvitation.Create(
			Guid.NewGuid(), Guid.NewGuid(), "user@test.com", "hash", DateTime.UtcNow.AddDays(1));

		Assert.True(invitation.IsPending());
	}

	[Fact]
	public void IsValid_ShouldReturnFalse_WhenExpired()
	{
		var invitation = EmailInvitation.Create(
			Guid.NewGuid(), Guid.NewGuid(), "user@test.com", "hash", DateTime.UtcNow.AddDays(-1));

		Assert.False(invitation.IsPending());
	}

	[Fact]
	public void IsValid_ShouldReturnFalse_WhenAlreadyAccepted()
	{
		var invitation = EmailInvitation.Create(
			Guid.NewGuid(), Guid.NewGuid(), "user@test.com", "hash", DateTime.UtcNow.AddDays(1));

		invitation.Accept();

		Assert.False(invitation.IsPending());
	}

	[Fact]
	public void Accept_ShouldSetAcceptedAt()
	{
		var invitation = EmailInvitation.Create(
			Guid.NewGuid(), Guid.NewGuid(), "user@test.com", "hash", DateTime.UtcNow.AddDays(1));

		invitation.Accept();

		Assert.NotNull(invitation.AcceptedAt);
		Assert.True(invitation.AcceptedAt <= DateTime.UtcNow);
	}

	[Fact]
	public void Accept_ShouldBeIdempotent_WhenCalledMultipleTimes()
	{
		var invitation = EmailInvitation.Create(
			Guid.NewGuid(), Guid.NewGuid(), "user@test.com", "hash", DateTime.UtcNow.AddDays(1));

		invitation.Accept();
		var firstAcceptedAt = invitation.AcceptedAt;

		invitation.Accept();
		Assert.Equal(firstAcceptedAt, invitation.AcceptedAt);
	}

	[Fact]
	public void Constructor_ShouldAcceptProvidedValues()
	{
		var id = Guid.NewGuid();
		var tripId = Guid.NewGuid();
		var inviterId = Guid.NewGuid();
		var email = "user@test.com";
		var tokenHash = "hash";
		var acceptedAt = DateTime.UtcNow;
		var expiresAt = DateTime.UtcNow.AddDays(7);
		var createdAt = DateTime.UtcNow;

		var invitation = new TripEmailInvitation(
			id, tripId, inviterId, email, tokenHash, acceptedAt, expiresAt, createdAt);

		Assert.Equal(id, invitation.Id);
		Assert.Equal(tripId, invitation.TripId);
		Assert.Equal(inviterId, invitation.InviterId);
		Assert.Equal(email, invitation.Email);
		Assert.Equal(tokenHash, invitation.TokenHash);
		Assert.Equal(acceptedAt, invitation.AcceptedAt);
		Assert.Equal(expiresAt, invitation.ExpiresAt);
		Assert.Equal(createdAt, invitation.CreatedAt);
	}
}
