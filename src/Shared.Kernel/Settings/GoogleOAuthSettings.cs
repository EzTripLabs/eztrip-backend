namespace Shared.Kernel.Settings;

public sealed class GoogleOAuthSettings
{
	public string ClientId { get; set; } = string.Empty;
	public string ClientSecret { get; set; } = string.Empty;
	public string CallbackUrl { get; set; } = string.Empty;
	public string FrontendCallbackUrl { get; set; } = string.Empty;
}
