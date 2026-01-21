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
