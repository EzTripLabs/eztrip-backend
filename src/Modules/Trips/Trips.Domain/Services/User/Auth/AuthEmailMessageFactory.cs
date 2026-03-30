using System.Text;
using Shared.Kernel.Contracts.Email;
using Shared.Kernel.Settings;

namespace Trips.Domain.Services.User.Auth;

public class AuthEmailMessageFactory
{
	private readonly AuthFlowSettings authFlowSettings;

	public AuthEmailMessageFactory(AppSettings appSettings)
	{
		authFlowSettings = appSettings.AuthFlowSettings;
	}

	public EmailMessage CreateEmailVerificationMessage(string email, string token, string redirectTo)
	{
		var confirmationUrl = BuildUrl(
			authFlowSettings.VerifyEmailPath,
			queryParamsDictionary: new()
			{
				["email"] = email,
				["token"] = token,
				["redirectTo"] = redirectTo,
			}
		);

		return new EmailMessage(
			To: email,
			Subject: "[EzTrip] Confirme seu e-mail",
			Body: $"Use este link para confirmar seu e-mail: {confirmationUrl}"
		);
	}

	public EmailMessage CreatePasswordResetMessage(string email, string token)
	{
		var resetUrl = BuildUrl(
			authFlowSettings.ResetPasswordPath,
			queryParamsDictionary: new()
			{
				["token"] = token,
			}
		);

		return new EmailMessage(
			To: email,
			Subject: "[EzTrip] Redefinição de senha",
			Body: $"Use este link para redefinir sua senha: {resetUrl}"
		);
	}

	private string BuildUrl(string path, Dictionary<string, string> queryParamsDictionary)
	{
		// TODO: Dar um jeito de enviar o e-mail aqui
		var baseUrl = authFlowSettings.FrontendBaseUrl.TrimEnd('/');
		var normalizedPath = path.StartsWith('/') ? path : $"/{path}";

		var queryParams = new StringBuilder();

		foreach (var queryParam in queryParamsDictionary)
		{
			if (string.IsNullOrWhiteSpace(queryParam.Value))
				continue;

			if (queryParams.Length == 0)
				queryParams.Append('?');
			else
				queryParams.Append('&');

			queryParams.Append($"{queryParam.Key}={Uri.EscapeDataString(queryParam.Value)}");
		}

		return $"{baseUrl}{normalizedPath}{queryParams}";
	}
}
