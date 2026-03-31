namespace Trips.Domain.Services.User.Auth.External;

public sealed class OAuthStatePayload
{
	public string Nonce { get; set; } = string.Empty;
	public string CodeVerifier { get; set; } = string.Empty;
	public string RedirectTo { get; set; } = "/trips";
}
