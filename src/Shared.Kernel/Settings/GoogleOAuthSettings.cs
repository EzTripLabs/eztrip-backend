namespace Shared.Kernel.Settings;

public sealed class GoogleOAuthSettings
{
	public string ClientId { get; set; } = string.Empty;
	public string ClientSecret { get; set; } = string.Empty;
	public string CallbackPath { get; set; } = "/auth/google/callback";
	public string FrontendCallbackPath { get; set; } = "/auth/callback";
}
