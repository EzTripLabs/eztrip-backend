using Trips.Domain.Services.User.Auth;

namespace Tests.Unit.Auth;

public class PasswordHasherTests
{
	[Fact]
	public void Hash_ShouldGenerateArgon2Hash()
	{
		var passwordHash = PasswordHasher.Hash("12345678");

		Assert.StartsWith("argon2id$", passwordHash, StringComparison.Ordinal);
	}

	[Fact]
	public void Verify_ShouldValidateArgon2Password()
	{
		const string password = "12345678";
		var passwordHash = PasswordHasher.Hash(password);

		var isValid = PasswordHasher.Verify(password, passwordHash);

		Assert.True(isValid);
	}

	[Fact]
	public void Verify_ShouldRejectInvalidArgon2Password()
	{
		var passwordHash = PasswordHasher.Hash("12345678");

		var isValid = PasswordHasher.Verify("invalid-password", passwordHash);

		Assert.False(isValid);
	}
}
