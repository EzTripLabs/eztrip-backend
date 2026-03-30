using Trips.Domain.Primitives;

namespace Trips.Domain.Entities.User.Account;

public class AccountActionToken : Entity
{
	public Guid Id { get; private set; }
	public Guid AccountId { get; private set; }
	public string TokenHash { get; private set; }
	public string Type { get; private set; }
	public DateTime ExpiresAt { get; private set; }
	public DateTime? UsedAt { get; private set; }
	public DateTime? RevokedAt { get; private set; }
	public DateTime CreatedAt { get; private set; }
	public DateTime UpdatedAt { get; private set; }

	public AccountActionToken() { }

	public AccountActionToken(
		Guid id,
		Guid accountId,
		string tokenHash,
		string type,
		DateTime expiresAt,
		DateTime? usedAt,
		DateTime? revokedAt,
		DateTime createdAt,
		DateTime updatedAt
	)
	{
		Id = id;
		AccountId = accountId;
		TokenHash = tokenHash;
		Type = type;
		ExpiresAt = expiresAt;
		UsedAt = usedAt;
		RevokedAt = revokedAt;
		CreatedAt = createdAt;
		UpdatedAt = updatedAt;
	}

	public static AccountActionToken Create(Guid accountId, string tokenHash, string type, DateTime expiresAt)
		=> new()
		{
			Id = Guid.CreateVersion7(),
			AccountId = accountId,
			TokenHash = tokenHash,
			Type = type,
			ExpiresAt = expiresAt,
			CreatedAt = DateTime.UtcNow,
			UpdatedAt = DateTime.UtcNow,
		};

	public bool IsAvailable() => UsedAt is null && RevokedAt is null && ExpiresAt > DateTime.UtcNow;

	public void MarkAsUsed()
	{
		UsedAt = DateTime.UtcNow;
		UpdatedAt = DateTime.UtcNow;
	}

	public void Revoke()
	{
		RevokedAt = DateTime.UtcNow;
		UpdatedAt = DateTime.UtcNow;
	}
}
