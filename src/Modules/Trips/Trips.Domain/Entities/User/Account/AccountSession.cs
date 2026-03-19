using Trips.Domain.Primitives;

namespace Trips.Domain.Entities.User.Account;

public class AccountSession : Entity
{
	public Guid Id { get; private set; }
	public Guid AccountId { get; private set; }
	public string RefreshTokenHash { get; private set; }
	public DateTime ExpiresAt { get; private set; }
	public DateTime? RevokedAt { get; private set; }
	public DateTime CreatedAt { get; private set; }
	public DateTime UpdatedAt { get; private set; }

	public AccountSession() { }

	public AccountSession(
		Guid id,
		Guid accountId,
		string refreshTokenHash,
		DateTime expiresAt,
		DateTime? revokedAt,
		DateTime createdAt,
		DateTime updatedAt
	)
	{
		Id = id;
		AccountId = accountId;
		RefreshTokenHash = refreshTokenHash;
		ExpiresAt = expiresAt;
		RevokedAt = revokedAt;
		CreatedAt = createdAt;
		UpdatedAt = updatedAt;
	}

	public static AccountSession Create(Guid accountId, string refreshTokenHash, DateTime expiresAt)
		=> new()
		{
			Id = Guid.CreateVersion7(),
			AccountId = accountId,
			RefreshTokenHash = refreshTokenHash,
			ExpiresAt = expiresAt,
			CreatedAt = DateTime.UtcNow,
			UpdatedAt = DateTime.UtcNow,
		};

	public bool IsAvailable() => RevokedAt is null && ExpiresAt > DateTime.UtcNow;

	public void Revoke()
	{
		RevokedAt = DateTime.UtcNow;
		UpdatedAt = DateTime.UtcNow;
	}
}
