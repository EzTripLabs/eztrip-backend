using System.Security.Cryptography;
using System.Text;
using Trips.Domain.ValueObjects.Invitations;

namespace Trips.Domain.Services.Trip.Invitations;

public sealed class InvitationLinkGenerator
{
	private readonly byte[] secret;
	private readonly string baseUrl;

	public InvitationLinkGenerator(string secret, string baseUrl)
	{
		this.secret = Encoding.UTF8.GetBytes(secret);
		this.baseUrl = baseUrl;
	}

	public InvitationLinkGenerated Generate(Guid invitationLinkId)
	{
		// 1. HMAC(invitationLinkId)
		using var hmac = new HMACSHA256(secret);
		var inputBytes = invitationLinkId.ToByteArray();
		var hmacBytes = hmac.ComputeHash(inputBytes);

		// 2. Token público (curto, URL-safe)
		var publicToken = Base62.Encode(hmacBytes.AsSpan(0, 16));

		// 3. Hash para persistência
		var tokenHash = Hash(publicToken);

		var invitationLinkUrl = $"{baseUrl}/{publicToken}";

		return new InvitationLinkGenerated(invitationLinkUrl, tokenHash);
	}

	private static string Hash(string token)
	{
		var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(token));

		return Convert.ToBase64String(bytes);
	}
}
