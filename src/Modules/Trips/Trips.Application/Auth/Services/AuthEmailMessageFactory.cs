using Shared.Kernel.Contracts.Email;
using Shared.Kernel.Settings;

namespace Trips.Application.Auth.Services;

public class AuthEmailMessageFactory
{
	private readonly AuthFlowSettings authFlowSettings;

	public AuthEmailMessageFactory(AppSettings appSettings)
	{
		authFlowSettings = appSettings.AuthFlowSettings;
	}

	public EmailMessage CreateEmailVerificationMessage(string email, string token)
	{
		var confirmationUrl = BuildUrl(authFlowSettings.VerifyEmailPath, token);

		return new EmailMessage(
			To: email,
			Subject: "[EzTrip] Confirme seu e-mail",
			Body: $"Use este link para confirmar seu e-mail: {confirmationUrl}"
		);
	}

	public EmailMessage CreatePasswordResetMessage(string email, string token)
	{
		var resetUrl = BuildUrl(authFlowSettings.ResetPasswordPath, token);

		return new EmailMessage(
			To: email,
			Subject: "[EzTrip] Redefinição de senha",
			Body: $"Use este link para redefinir sua senha: {resetUrl}"
		);
	}

	private string BuildUrl(string path, string token)
	{
		var baseUrl = authFlowSettings.FrontendBaseUrl.TrimEnd('/');
		var normalizedPath = path.StartsWith('/') ? path : $"/{path}";
		return $"{baseUrl}{normalizedPath}?token={Uri.EscapeDataString(token)}";
	}
}
