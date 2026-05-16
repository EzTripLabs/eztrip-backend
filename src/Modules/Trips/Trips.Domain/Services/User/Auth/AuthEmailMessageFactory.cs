using System.Text;
using Shared.Kernel.Email.Contracts;
using Shared.Kernel.Email.Localization;
using Shared.Kernel.Email.Models;
using Shared.Kernel.Settings;

namespace Trips.Domain.Services.User.Auth;

public class AuthEmailMessageFactory
{
    private readonly AuthFlowSettings authFlowSettings;
    private readonly IEmailLocalizer localizer;
    private readonly ITemplateRenderer templateRenderer;

    public AuthEmailMessageFactory(
        AppSettings appSettings,
        IEmailLocalizer localizer,
        ITemplateRenderer templateRenderer)
    {
        authFlowSettings = appSettings.AuthFlowSettings;
        this.localizer = localizer;
        this.templateRenderer = templateRenderer;
    }

    public async Task<EmailMessage> CreateEmailVerificationMessageAsync(
        string email, string token, string redirectTo, string userName, string language = "ptBR")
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

        var helloText = localizer.TranslateWithParams(
            EmailTranslationKeys.VerificationHello, language, userName);

        var subject = localizer.Translate(EmailTranslationKeys.VerificationSubject, language);
        var html = await templateRenderer.RenderAsync("EmailVerification", language, new
        {
            confirmationUrl,
            unsubscribeUrl = "#",
            year = DateTime.UtcNow.Year,
            helloText
        });

        var plainBody = $"{helloText}\n\n{localizer.Translate(EmailTranslationKeys.VerificationBody, language)}\n\n{confirmationUrl}";

        return new EmailMessage(EmailType.EmailVerification, email, subject)
        {
            BodyHtml = html,
            BodyPlain = plainBody,
            Language = language
        };
    }

    public async Task<EmailMessage> CreateEmailVerificationResendMessageAsync(
        string email, string token, string redirectTo, string userName, string language = "ptBR")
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

		var helloText = localizer.TranslateWithParams(
			EmailTranslationKeys.VerificationHello, language, userName);

		var subject = localizer.Translate(EmailTranslationKeys.VerificationResendSubject, language);
        var html = await templateRenderer.RenderAsync("EmailVerificationResend", language, new
        {
            confirmationUrl,
            unsubscribeUrl = "#",
            year = DateTime.UtcNow.Year,
			helloText
		});

        var plainBody = $"{localizer.Translate(EmailTranslationKeys.VerificationResendBody, language)}\n\n{confirmationUrl}";

        return new EmailMessage(EmailType.EmailVerificationResend, email, subject)
        {
            BodyHtml = html,
            BodyPlain = plainBody,
            Language = language
        };
    }

    public async Task<EmailMessage> CreatePasswordResetMessageAsync(
        string email, string token, string? userName, string language = "ptBR")
    {
        var resetUrl = BuildUrl(
            authFlowSettings.ResetPasswordPath,
            queryParamsDictionary: new()
            {
                ["token"] = token,
            }
        );

        var helloText = !string.IsNullOrWhiteSpace(userName)
            ? localizer.TranslateWithParams(EmailTranslationKeys.ResetHello, language, userName)
            : null;

        var subject = localizer.Translate(EmailTranslationKeys.ResetSubject, language);
        var html = await templateRenderer.RenderAsync("PasswordReset", language, new
        {
            resetUrl,
            unsubscribeUrl = "#",
            year = DateTime.UtcNow.Year,
            helloText
        });

        var plainBody = helloText is not null
            ? $"{helloText}\n\n{localizer.Translate(EmailTranslationKeys.ResetBody, language)}\n\n{resetUrl}"
            : $"{localizer.Translate(EmailTranslationKeys.ResetBody, language)}\n\n{resetUrl}";

        return new EmailMessage(EmailType.PasswordReset, email, subject)
        {
            BodyHtml = html,
            BodyPlain = plainBody,
            Language = language
        };
    }

    private string BuildUrl(string path, Dictionary<string, string> queryParamsDictionary)
    {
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
