using System.Security.Cryptography;
using System.Text;
using Shared.Kernel.Settings;
using Trips.Domain.ValueObjects.Invitations;

namespace Trips.Domain.Services.Trip.Invitations;

public sealed class InvitationGenerator
{
	private readonly byte[] secret;
	private readonly UrlSettings urlSettings;
	private readonly InvitationLinkSettings invitationLinkSettings;
	private readonly EmailInvitationSettings emailInvitationSettings;

	public InvitationGenerator(AppSettings appSettings)
	{
		this.urlSettings = appSettings.UrlSettings;
		this.invitationLinkSettings = appSettings.InvitationLinkSettings;
		this.emailInvitationSettings = appSettings.EmailInvitationSettings;

		this.secret = Encoding.UTF8.GetBytes(invitationLinkSettings.Secret);
	}

	public InvitationGenerated Generate(Guid invitationId, InvitationGeneratorStrategy strategy)
	{
		// 1. HMAC(invitationLinkId)
		using var hmac = new HMACSHA256(secret);
		var inputBytes = invitationId.ToByteArray();
		var hmacBytes = hmac.ComputeHash(inputBytes);

		// 2. Token público (curto, URL-safe)
		var publicToken = Base62.Encode(hmacBytes.AsSpan(0, 16));

		// 3. Hash para persistência
		var tokenHash = Hash(publicToken);

		var invitationLinkUrl = strategy is InvitationGeneratorStrategy.ForInvitationLink
			? $"{urlSettings.FrontendOrigin}{invitationLinkSettings.BasePath}/{publicToken}"
			: $"{urlSettings.FrontendOrigin}{emailInvitationSettings.Path}/{publicToken}";

		return new InvitationGenerated(invitationLinkUrl, tokenHash);
	}

	public static string Hash(string token)
	{
		var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(token));

		return Convert.ToBase64String(bytes);
	}
}

public enum InvitationGeneratorStrategy
{
	ForInvitationLink = 1,
	ForEmailInvitation = 2,
}
