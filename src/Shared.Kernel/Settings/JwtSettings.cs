namespace Shared.Kernel.Settings;

public sealed class JwtSettings
{
	public string Issuer { get; set; }
	public string Audience { get; set; }
	public string SecretKey { get; set; }
	public string AccessTokenExpirationMinutes { get; set; }
	public string RefreshTokenExpirationDays { get; set; }

	public JwtSettings() { }
}
