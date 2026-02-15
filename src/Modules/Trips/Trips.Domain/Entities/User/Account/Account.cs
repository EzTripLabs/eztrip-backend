using Trips.Domain.Primitives;

namespace Trips.Domain.Entities.User.Account;

public class Account : Entity
{
	public Guid Id { get; private set; }
	public Guid UserId { get; private set; }
	public string Email { get; private set; }
	public string PasswordHash { get; private set; }
	public string RefreshToken { get; private set; }
	public DateTime? RefreshTokenExpiresAt { get; private set; }
	public bool Active { get; private set; }
	public DateTime CreatedAt { get; private set; }
	public DateTime UpdatedAt { get; private set; }

	public Account() { }

	public Account(
		Guid id,
		Guid userId,
		string email,
		string passwordHash,
		string refreshToken,
		DateTime? refreshTokenExpiresAt,
		bool active,
		DateTime createdAt,
		DateTime updatedAt
	)
	{
		Id = id;
		UserId = userId;
		Email = email;
		PasswordHash = passwordHash;
		RefreshToken = refreshToken;
		RefreshTokenExpiresAt = refreshTokenExpiresAt;
		Active = active;
		CreatedAt = createdAt;
		UpdatedAt = updatedAt;
	}

	public static Account Create(Guid userId, string email, string passwordHash)
	{
		var account = new Account()
		{
			Id = Guid.CreateVersion7(),
			UserId = userId,
			Email = email,
			PasswordHash = passwordHash,
			RefreshToken = null,
			RefreshTokenExpiresAt = null,
			Active = true,
			CreatedAt = DateTime.UtcNow,
			UpdatedAt = DateTime.UtcNow,
		};

		return account;
	}

	public void UpdateRefreshToken(string refreshToken, DateTime refreshTokenExpiresAt)
	{
		RefreshToken = refreshToken;
		RefreshTokenExpiresAt = refreshTokenExpiresAt;
	}

	public void ClearRefreshToken()
	{
		RefreshToken = null;
		RefreshTokenExpiresAt = null;
	}
}
