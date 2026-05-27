using Trips.Domain.Primitives;

namespace Trips.Domain.Entities.User.Account;

public class Account : Entity
{
	public Guid Id { get; private set; }
	public Guid UserId { get; private set; }
	public string Email { get; private set; }
	public string? PasswordHash { get; private set; }
	public DateTime? EmailVerifiedAt { get; private set; }
	public DateTime? PasswordChangedAt { get; private set; }
	public bool Active { get; private set; }
	public DateTime CreatedAt { get; private set; }
	public DateTime UpdatedAt { get; private set; }

	public Account() { }

	public Account(
		Guid id,
		Guid userId,
		string email,
		string? passwordHash,
		DateTime? emailVerifiedAt,
		DateTime? passwordChangedAt,
		bool active,
		DateTime createdAt,
		DateTime updatedAt
	)
	{
		Id = id;
		UserId = userId;
		Email = email;
		PasswordHash = passwordHash;
		EmailVerifiedAt = emailVerifiedAt;
		PasswordChangedAt = passwordChangedAt;
		Active = active;
		CreatedAt = createdAt;
		UpdatedAt = updatedAt;
	}

	public static Account Create(Guid userId, string email, string? passwordHash, bool isEmailVerified = false)
	{
		var account = new Account()
		{
			Id = Guid.CreateVersion7(),
			UserId = userId,
			Email = email,
			PasswordHash = passwordHash,
			EmailVerifiedAt = isEmailVerified ? DateTime.UtcNow : null,
			PasswordChangedAt = null,
			Active = true,
			CreatedAt = DateTime.UtcNow,
			UpdatedAt = DateTime.UtcNow,
		};

		return account;
	}

	public bool IsEmailVerified() => EmailVerifiedAt is not null;

	public void MarkEmailAsVerified()
	{
		if (EmailVerifiedAt is null)
		{
			EmailVerifiedAt = DateTime.UtcNow;
			UpdatedAt = DateTime.UtcNow;
		}
	}

	public bool HasLocalPassword() => string.IsNullOrWhiteSpace(PasswordHash) == false;

	public void UpdatePassword(string passwordHash)
	{
		PasswordHash = passwordHash;
		PasswordChangedAt = DateTime.UtcNow;
		UpdatedAt = DateTime.UtcNow;
	}

	public void MarkAsDeleted()
	{
		Active = false;
		UpdatedAt = DateTime.UtcNow;
	}
}
