using System.Text;
using Shared.Kernel.Email.Configuration;
using Shared.Kernel.Email.Contracts;
using Shared.Kernel.Email.Localization;
using Shared.Kernel.Email.Models;
using Shared.Kernel.Email.Security;
using Shared.Kernel.Settings;

namespace Trips.Domain.Services.User.Auth;

public class AuthEmailMessageFactory
{
	private readonly AuthFlowSettings authFlowSettings;
	private readonly UrlSettings urlSettings;
	private readonly IEmailLocalizer localizer;
	private readonly ITemplateRenderer templateRenderer;
	private readonly EmailUnsubscribeTokenGenerator unsubscribeTokenGenerator;
	private readonly EmailUnsubscribeSettings unsubscribeSettings;

	public AuthEmailMessageFactory(
		AppSettings appSettings,
		IEmailLocalizer localizer,
		ITemplateRenderer templateRenderer,
		EmailUnsubscribeTokenGenerator unsubscribeTokenGenerator,
		EmailOptions emailOptions)
	{
		authFlowSettings = appSettings.AuthFlowSettings;
		urlSettings = appSettings.UrlSettings;
		this.localizer = localizer;
		this.templateRenderer = templateRenderer;
		this.unsubscribeTokenGenerator = unsubscribeTokenGenerator;
		this.unsubscribeSettings = emailOptions.Unsubscribe;
	}

	private string BuildUnsubscribeUrl(string email)
	{
		var token = unsubscribeTokenGenerator.GenerateToken(email);
		var encodedEmail = Uri.EscapeDataString(email);
		var encodedToken = Uri.EscapeDataString(token);
		return $"{urlSettings.FullApiBaseUrl}{unsubscribeSettings.UnsubscribePath}?email={encodedEmail}&token={encodedToken}";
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

		var unsubscribeUrl = BuildUnsubscribeUrl(email);
		var html = await templateRenderer.RenderAsync("EmailVerification", language, new
		{
			confirmationUrl,
			unsubscribeUrl,
			year = DateTime.UtcNow.Year,
			helloText
		});

		var plainBody = $"{helloText}\n\n{localizer.Translate(EmailTranslationKeys.VerificationBody, language)}\n\n{confirmationUrl}";

		return new EmailMessage(EmailType.EmailVerification, email, subject)
		{
			BodyHtml = html,
			BodyPlain = plainBody,
			Language = language,
			BypassUnsubscribeCheck = true,
			Metadata = new Dictionary<string, string> { ["unsubscribeUrl"] = unsubscribeUrl }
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

		var unsubscribeUrl = BuildUnsubscribeUrl(email);
		var html = await templateRenderer.RenderAsync("EmailVerificationResend", language, new
		{
			confirmationUrl,
			unsubscribeUrl,
			year = DateTime.UtcNow.Year,
			helloText
		});

		var plainBody = $"{localizer.Translate(EmailTranslationKeys.VerificationResendBody, language)}\n\n{confirmationUrl}";

		return new EmailMessage(EmailType.EmailVerificationResend, email, subject)
		{
			BodyHtml = html,
			BodyPlain = plainBody,
			Language = language,
			BypassUnsubscribeCheck = true,
			Metadata = new Dictionary<string, string> { ["unsubscribeUrl"] = unsubscribeUrl }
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

		var unsubscribeUrl = BuildUnsubscribeUrl(email);
		var html = await templateRenderer.RenderAsync("PasswordReset", language, new
		{
			resetUrl,
			unsubscribeUrl,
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
			Language = language,
			BypassUnsubscribeCheck = true,
			Metadata = new Dictionary<string, string> { ["unsubscribeUrl"] = unsubscribeUrl }
		};
	}

	public async Task<EmailMessage> CreateEmailInvitationMessageAsync(
		string email,
		string invitationUrl,
		string tripName,
		string invitedByUserName,
		bool isExistingUser,
		string? userName,
		string language = "ptBR")
	{
		var helloText = localizer.TranslateWithParams(
			EmailTranslationKeys.EmailInvitationHello, language, userName ?? string.Empty);

		var bodyText = isExistingUser
			? localizer.TranslateWithParams(EmailTranslationKeys.EmailInvitationBodyExistingUser, language, invitedByUserName, tripName)
			: localizer.TranslateWithParams(EmailTranslationKeys.EmailInvitationBodyNewUser, language, invitedByUserName, tripName);

		var ctaText = isExistingUser
			? localizer.Translate(EmailTranslationKeys.EmailInvitationCtaExistingUser, language)
			: localizer.Translate(EmailTranslationKeys.EmailInvitationCtaNewUser, language);

		var subjectText = localizer.TranslateWithParams(EmailTranslationKeys.EmailInvitationSubject, language, invitedByUserName);

		var previewText = localizer.TranslateWithParams(EmailTranslationKeys.EmailInvitationPreview, language, invitedByUserName, tripName);

		var footerText = localizer.TranslateWithParams(EmailTranslationKeys.EmailInvitationFooter, language, invitedByUserName);

		var unsubscribeUrl = BuildUnsubscribeUrl(email);

		var html = await templateRenderer.RenderAsync("EmailInvitation", language, new
		{
			subjectText,
			previewText,
			invitationUrl,
			unsubscribeUrl,
			year = DateTime.UtcNow.Year,
			helloText,
			bodyText,
			ctaText,
			footerText,
		});

		var bodyPlain = $"{helloText}\n\n{bodyText}\n\n{invitationUrl}";

		return new EmailMessage(EmailType.EmailInvitation, email, subjectText)
		{
			BodyHtml = html,
			BodyPlain = bodyPlain,
			Language = language,
			BypassUnsubscribeCheck = false,
			Metadata = new Dictionary<string, string> { ["unsubscribeUrl"] = unsubscribeUrl }
		};
	}

	private string BuildUrl(string path, Dictionary<string, string> queryParamsDictionary)
	{
		var baseUrl = urlSettings.FrontendOrigin;
		var normalizedPath = path.StartsWith('/') ? path : $"/{path}";

        var plainBody = $"{helloText}\n\n{localizer.Translate(EmailTranslationKeys.VerificationBody, language)}\n\n{confirmationUrl}";

        return new EmailMessage(EmailType.EmailVerification, email, subject)
        {
            BodyHtml = html,
            BodyPlain = plainBody,
            Language = language,
            BypassUnsubscribeCheck = true,
            Metadata = new Dictionary<string, string> { ["unsubscribeUrl"] = unsubscribeUrl }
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

        var unsubscribeUrl = BuildUnsubscribeUrl(email);
        var html = await templateRenderer.RenderAsync("EmailVerificationResend", language, new
        {
            confirmationUrl,
            unsubscribeUrl,
            year = DateTime.UtcNow.Year,
			helloText
		});

        var plainBody = $"{localizer.Translate(EmailTranslationKeys.VerificationResendBody, language)}\n\n{confirmationUrl}";

        return new EmailMessage(EmailType.EmailVerificationResend, email, subject)
        {
            BodyHtml = html,
            BodyPlain = plainBody,
            Language = language,
            BypassUnsubscribeCheck = true,
            Metadata = new Dictionary<string, string> { ["unsubscribeUrl"] = unsubscribeUrl }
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

        var unsubscribeUrl = BuildUnsubscribeUrl(email);
        var html = await templateRenderer.RenderAsync("PasswordReset", language, new
        {
            resetUrl,
            unsubscribeUrl,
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
            Language = language,
            BypassUnsubscribeCheck = true,
            Metadata = new Dictionary<string, string> { ["unsubscribeUrl"] = unsubscribeUrl }
        };
    }

    private string BuildUrl(string path, Dictionary<string, string> queryParamsDictionary)
    {
        var baseUrl = urlSettings.FrontendOrigin;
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
