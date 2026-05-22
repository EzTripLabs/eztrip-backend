using System.Security.Cryptography;
using System.Text;
using Shared.Kernel.Settings;
using Trips.Domain.ValueObjects.Invitations;

namespace Trips.Domain.Services.Trip.Invitations;

public sealed class InvitationLinkGenerator
{
	private readonly byte[] secret;
	private readonly UrlSettings urlSettings;
	private readonly InvitationLinkSettings invitationLinkSettings;

	public InvitationLinkGenerator(AppSettings appSettings)
	{
		this.urlSettings = appSettings.UrlSettings;
		this.invitationLinkSettings = appSettings.InvitationLinkSettings;

		this.secret = Encoding.UTF8.GetBytes(invitationLinkSettings.Secret);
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

		var invitationLinkUrl = $"{urlSettings.FrontendOrigin}{invitationLinkSettings.BasePath}/{publicToken}";

		return new InvitationLinkGenerated(invitationLinkUrl, tokenHash);
	}

	private static string Hash(string token)
	{
		var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(token));

		return Convert.ToBase64String(bytes);
	}
}
