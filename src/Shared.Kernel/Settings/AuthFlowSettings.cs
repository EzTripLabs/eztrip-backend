namespace Shared.Kernel.Settings;

public sealed class AuthFlowSettings
{
	public int EmailVerificationExpirationHours { get; set; }
	public int PasswordResetExpirationMinutes { get; set; }
	public string FrontendBaseUrl { get; set; }
	public string VerifyEmailPath { get; set; }
	public string ResetPasswordPath { get; set; }

	public AuthFlowSettings() { }
}
