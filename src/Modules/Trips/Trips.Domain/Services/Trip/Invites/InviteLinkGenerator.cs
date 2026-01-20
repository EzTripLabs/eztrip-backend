using System.Numerics;
using System.Security.Cryptography;
using System.Text;
using Trips.Domain.ValueObjects.Invites;

namespace Trips.Domain.Services.Trip.Invites;

public sealed class InviteLinkGenerator
{
	private readonly byte[] secret;
	private readonly string baseUrl;

	public InviteLinkGenerator(string secret, string baseUrl)
	{
		this.secret = Encoding.UTF8.GetBytes(secret);
		this.baseUrl = baseUrl;
	}

	public InviteLinkGenerated Generate(Guid inviteLinkId)
	{
		// 1. HMAC(inviteLinkId)
		using var hmac = new HMACSHA256(secret);
		var inputBytes = inviteLinkId.ToByteArray();
		var hmacBytes = hmac.ComputeHash(inputBytes);

		// 2. Token público (curto, URL-safe)
		var publicToken = Base62.Encode(hmacBytes.AsSpan(0, 16));
		// 128 bits já é mais que suficiente

		// 3. Hash para persistência
		var tokenHash = Hash(publicToken);

		var inviteLinkUrl = $"{baseUrl}/{publicToken}";

		return new InviteLinkGenerated(inviteLinkUrl, tokenHash);
	}

	private static string Hash(string token)
	{
		var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(token));

		return Convert.ToBase64String(bytes);
	}
}

internal static class Base62
{
	private const string Alphabet = "0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";

	public static string Encode(ReadOnlySpan<byte> data)
	{
		var value = new BigInteger(data, isUnsigned: true, isBigEndian: true);
		if (value == 0)
			return Alphabet[0].ToString();

		var sb = new StringBuilder();
		while (value > 0)
		{
			value = BigInteger.DivRem(value, 62, out var remainder);
			sb.Insert(0, Alphabet[(int)remainder]);
		}

		return sb.ToString();
	}
}
