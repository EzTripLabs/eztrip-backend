using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Konscious.Security.Cryptography;

namespace Trips.Domain.Services.User.Auth;

public static class PasswordHasher
{
	private const int Argon2Version = 19;
	private const int SaltSize = 16;
	private const int HashSize = 32;
	private const int DegreeOfParallelism = 1;
	private const int Iterations = 3;
	private const int MemorySizeKb = 65536;

	public static string Hash(string password)
	{
		var salt = RandomNumberGenerator.GetBytes(SaltSize);
		var hash = HashArgon2(password, salt, DegreeOfParallelism, Iterations, MemorySizeKb, HashSize);

		return string.Create(
			CultureInfo.InvariantCulture,
			$"argon2id$v={Argon2Version}$m={MemorySizeKb},t={Iterations},p={DegreeOfParallelism}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}"
		);
	}

	public static bool Verify(string password, string passwordHash)
	{
		if (string.IsNullOrWhiteSpace(passwordHash))
			return false;

		return VerifyArgon2(password, passwordHash);
	}

	private static bool VerifyArgon2(string password, string passwordHash)
	{
		var segments = passwordHash.Split('$', StringSplitOptions.RemoveEmptyEntries);

		if (segments.Length != 5 || !string.Equals(segments[0], "argon2id", StringComparison.Ordinal))
			return false;

		if (!TryParseVersion(segments[1], out var version) || version != Argon2Version)
			return false;

		if (!TryParseParameters(segments[2], out var memorySizeKb, out var iterations, out var degreeOfParallelism))
			return false;

		try
		{
			var salt = Convert.FromBase64String(segments[3]);
			var expectedHash = Convert.FromBase64String(segments[4]);
			var computedHash = HashArgon2(
				password,
				salt,
				degreeOfParallelism,
				iterations,
				memorySizeKb,
				expectedHash.Length
			);

			return CryptographicOperations.FixedTimeEquals(computedHash, expectedHash);
		}
		catch (FormatException)
		{
			return false;
		}
	}

	private static bool TryParseVersion(string versionSegment, out int version)
	{
		version = default;

		if (!versionSegment.StartsWith("v=", StringComparison.Ordinal))
			return false;

		return int.TryParse(versionSegment["v=".Length..], out version);
	}

	private static bool TryParseParameters(
		string parameterSegment,
		out int memorySizeKb,
		out int iterations,
		out int degreeOfParallelism
	)
	{
		memorySizeKb = default;
		iterations = default;
		degreeOfParallelism = default;

		var parameters = parameterSegment.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

		foreach (var parameter in parameters)
		{
			var parts = parameter.Split('=', 2, StringSplitOptions.TrimEntries);

			if (parts.Length != 2 || !int.TryParse(parts[1], out var value))
				return false;

			switch (parts[0])
			{
				case "m":
					memorySizeKb = value;
					break;
				case "t":
					iterations = value;
					break;
				case "p":
					degreeOfParallelism = value;
					break;
				default:
					return false;
			}
		}

		return memorySizeKb > 0 && iterations > 0 && degreeOfParallelism > 0;
	}

	private static byte[] HashArgon2(
		string password,
		byte[] salt,
		int degreeOfParallelism,
		int iterations,
		int memorySizeKb,
		int hashSize
	)
	{
		var argon2 = new Argon2id(Encoding.UTF8.GetBytes(password))
		{
			Salt = salt,
			DegreeOfParallelism = degreeOfParallelism,
			Iterations = iterations,
			MemorySize = memorySizeKb,
		};

		return argon2.GetBytes(hashSize);
	}
}
