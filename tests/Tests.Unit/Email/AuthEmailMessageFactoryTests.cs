using NSubstitute;
using Shared.Kernel.Email.Contracts;
using Shared.Kernel.Email.Localization;
using Shared.Kernel.Email.Models;
using Shared.Kernel.Settings;
using Trips.Domain.Services.User.Auth;

namespace Tests.Unit.Email;

public class AuthEmailMessageFactoryTests
{
    private static string GetModelProperty(object model, string propertyName)
    {
        return model.GetType().GetProperty(propertyName)?.GetValue(model)?.ToString() ?? string.Empty;
    }

    private static bool ModelPropertyContains(object model, string propertyName, string value)
    {
        return GetModelProperty(model, propertyName).Contains(value);
    }

    private static bool ModelPropertyEquals(object model, string propertyName, string expected)
    {
        return GetModelProperty(model, propertyName) == expected;
    }

    private static bool ModelPropertyIsNull(object model, string propertyName)
    {
        return model.GetType().GetProperty(propertyName)?.GetValue(model) is null;
    }

    private static bool ModelPropertyEqualsValue(object model, string propertyName, object expected)
    {
        return expected.Equals(model.GetType().GetProperty(propertyName)?.GetValue(model));
    }

    private readonly AuthFlowSettings authFlowSettings = new()
    {
        FrontendBaseUrl = "https://eztrip.com",
        VerifyEmailPath = "/verify-email",
        ResetPasswordPath = "/reset-password",
        EmailVerificationExpirationHours = 24,
        PasswordResetExpirationMinutes = 30
    };

    private readonly IEmailLocalizer localizer = Substitute.For<IEmailLocalizer>();
    private readonly ITemplateRenderer templateRenderer = Substitute.For<ITemplateRenderer>();
    private readonly AuthEmailMessageFactory factory;

    public AuthEmailMessageFactoryTests()
    {
        var appSettings = new AppSettings
        {
            AuthFlowSettings = authFlowSettings,
            JwtSettings = null!,
            GoogleOAuthSettings = null!,
            SmtpSettings = null!
        };

        factory = new AuthEmailMessageFactory(appSettings, localizer, templateRenderer);
    }

    [Fact]
    public async Task CreateEmailVerificationMessageAsync_ShouldReturnMessage_WithCorrectTypeAndEmail()
    {
        var result = await factory.CreateEmailVerificationMessageAsync(
            "user@test.com", "abc123", "/home", "John");

        Assert.Equal(EmailType.EmailVerification, result.Type);
        Assert.Equal("user@test.com", result.To);
        Assert.Equal("ptBR", result.Language);
    }

    [Fact]
    public async Task CreateEmailVerificationMessageAsync_ShouldBuildConfirmationUrl_WithAllQueryParams()
    {
        await factory.CreateEmailVerificationMessageAsync(
            "user@test.com", "token123", "/dashboard", "John");

        await templateRenderer.Received(1).RenderAsync(
            "EmailVerification",
            Arg.Any<string>(),
            Arg.Is<object>(model =>
                ModelPropertyContains(model, "confirmationUrl", "email=user%40test.com") &&
                ModelPropertyContains(model, "confirmationUrl", "token=token123") &&
                ModelPropertyContains(model, "confirmationUrl", "redirectTo=%2Fdashboard")),
            default);
    }

    [Fact]
    public async Task CreateEmailVerificationMessageAsync_ShouldRenderTemplate_WithHelloText()
    {
        localizer.TranslateWithParams(EmailTranslationKeys.VerificationHello, "ptBR", "John")
            .Returns("Hello, John!");

        await factory.CreateEmailVerificationMessageAsync(
            "user@test.com", "token", "/home", "John");

        await templateRenderer.Received(1).RenderAsync(
            "EmailVerification",
            "ptBR",
            Arg.Is<object>(model => ModelPropertyEquals(model, "helloText", "Hello, John!")),
            default);
    }

    [Fact]
    public async Task CreateEmailVerificationMessageAsync_ShouldUseDefaultLanguage_WhenNotSpecified()
    {
        localizer.Translate(EmailTranslationKeys.VerificationSubject, "ptBR").Returns("[EzTrip] Confirme seu e-mail");

        var result = await factory.CreateEmailVerificationMessageAsync(
            "user@test.com", "token", "/home", "John");

        Assert.Equal("ptBR", result.Language);
    }

    [Fact]
    public async Task CreateEmailVerificationMessageAsync_ShouldUseProvidedLanguage()
    {
        localizer.Translate(EmailTranslationKeys.VerificationSubject, "enUS").Returns("[EzTrip] Confirm your email");

        var result = await factory.CreateEmailVerificationMessageAsync(
            "user@test.com", "token", "/home", "John", "enUS");

        Assert.Equal("enUS", result.Language);
    }

    [Fact]
    public async Task CreateEmailVerificationMessageAsync_ShouldTranslateSubject()
    {
        localizer.Translate(EmailTranslationKeys.VerificationSubject, "ptBR")
            .Returns("[EzTrip] Confirme seu e-mail");

        var result = await factory.CreateEmailVerificationMessageAsync(
            "user@test.com", "token", "/home", "John");

        Assert.Equal("[EzTrip] Confirme seu e-mail", result.Subject);
    }

    [Fact]
    public async Task CreateEmailVerificationMessageAsync_ShouldSetBodyHtml_FromRenderedTemplate()
    {
        templateRenderer.RenderAsync("EmailVerification", "ptBR", Arg.Any<object>(), default)
            .Returns("<html><body>Verified!</body></html>");

        var result = await factory.CreateEmailVerificationMessageAsync(
            "user@test.com", "token", "/home", "John");

        Assert.Equal("<html><body>Verified!</body></html>", result.BodyHtml);
    }

    [Fact]
    public async Task CreateEmailVerificationMessageAsync_ShouldSetBodyPlain()
    {
        localizer.Translate(EmailTranslationKeys.VerificationBody, "ptBR")
            .Returns("Use the link below to verify your email.");

        var result = await factory.CreateEmailVerificationMessageAsync(
            "user@test.com", "token", "/home", "John");

        Assert.NotNull(result.BodyPlain);
        Assert.Contains("Use the link below to verify your email.", result.BodyPlain);
        Assert.Contains("https://eztrip.com/verify-email", result.BodyPlain);
    }

    [Fact]
    public async Task CreateEmailVerificationResendMessageAsync_ShouldReturnMessage_WithCorrectType()
    {
        var result = await factory.CreateEmailVerificationResendMessageAsync(
            "user@test.com", "token456", "/home", "John");

        Assert.Equal(EmailType.EmailVerificationResend, result.Type);
        Assert.Equal("user@test.com", result.To);
    }

    [Fact]
    public async Task CreateEmailVerificationResendMessageAsync_ShouldBuildConfirmationUrl()
    {
        await factory.CreateEmailVerificationResendMessageAsync(
            "user@test.com", "abc", "/profile", "John");

        await templateRenderer.Received(1).RenderAsync(
            "EmailVerificationResend",
            Arg.Any<string>(),
            Arg.Is<object>(model => ModelPropertyContains(model, "confirmationUrl", "token=abc")),
            default);
    }

    [Fact]
    public async Task CreateEmailVerificationResendMessageAsync_ShouldRenderTemplate_WithHelloText()
    {
        localizer.TranslateWithParams(EmailTranslationKeys.VerificationHello, "ptBR", "John")
            .Returns("Hello, John!");

        await factory.CreateEmailVerificationResendMessageAsync(
            "user@test.com", "token", "/home", "John");

        await templateRenderer.Received(1).RenderAsync(
            "EmailVerificationResend",
            "ptBR",
            Arg.Is<object>(model => ModelPropertyEquals(model, "helloText", "Hello, John!")),
            default);
    }

    [Fact]
    public async Task CreatePasswordResetMessageAsync_ShouldReturnMessage_WithCorrectType()
    {
        var result = await factory.CreatePasswordResetMessageAsync(
            "user@test.com", "reset-token", "John");

        Assert.Equal(EmailType.PasswordReset, result.Type);
        Assert.Equal("user@test.com", result.To);
    }

    [Fact]
    public async Task CreatePasswordResetMessageAsync_ShouldBuildResetUrl_WithToken()
    {
        await factory.CreatePasswordResetMessageAsync("user@test.com", "secret-token", "John");

        await templateRenderer.Received(1).RenderAsync(
            "PasswordReset",
            Arg.Any<string>(),
            Arg.Is<object>(model =>
                ModelPropertyContains(model, "resetUrl", "token=secret-token") &&
                ModelPropertyContains(model, "resetUrl", "https://eztrip.com/reset-password")),
            default);
    }

    [Fact]
    public async Task CreatePasswordResetMessageAsync_ShouldIncludeHelloText_WhenUserNameProvided()
    {
        localizer.TranslateWithParams(EmailTranslationKeys.ResetHello, "ptBR", "John")
            .Returns("Hello, John!");

        await factory.CreatePasswordResetMessageAsync("user@test.com", "token", "John");

        await templateRenderer.Received(1).RenderAsync(
            "PasswordReset",
            "ptBR",
            Arg.Is<object>(model => ModelPropertyEquals(model, "helloText", "Hello, John!")),
            default);
    }

    [Fact]
    public async Task CreatePasswordResetMessageAsync_ShouldNotIncludeHelloText_WhenUserNameIsNull()
    {
        await factory.CreatePasswordResetMessageAsync("user@test.com", "token", null);

        await templateRenderer.Received(1).RenderAsync(
            "PasswordReset",
            "ptBR",
            Arg.Is<object>(model => ModelPropertyIsNull(model, "helloText")),
            default);
    }

    [Fact]
    public async Task CreatePasswordResetMessageAsync_ShouldNotIncludeHelloText_WhenUserNameIsEmpty()
    {
        await factory.CreatePasswordResetMessageAsync("user@test.com", "token", "");

        await templateRenderer.Received(1).RenderAsync(
            "PasswordReset",
            "ptBR",
            Arg.Is<object>(model => ModelPropertyIsNull(model, "helloText")),
            default);
    }

    [Fact]
    public async Task CreatePasswordResetMessageAsync_ShouldTranslateSubject()
    {
        localizer.Translate(EmailTranslationKeys.ResetSubject, "ptBR")
            .Returns("[EzTrip] Redefinição de senha");

        var result = await factory.CreatePasswordResetMessageAsync(
            "user@test.com", "token", "John");

        Assert.Equal("[EzTrip] Redefinição de senha", result.Subject);
    }

    [Fact]
    public async Task CreatePasswordResetMessageAsync_ShouldSetBodyHtml_FromRenderedTemplate()
    {
        templateRenderer.RenderAsync("PasswordReset", "ptBR", Arg.Any<object>(), default)
            .Returns("<html><body>Reset Password</body></html>");

        var result = await factory.CreatePasswordResetMessageAsync(
            "user@test.com", "token", "John");

        Assert.Equal("<html><body>Reset Password</body></html>", result.BodyHtml);
    }

    [Fact]
    public async Task CreatePasswordResetMessageAsync_ShouldSkipQueryParam_WhenValueIsEmpty()
    {
        var result = await factory.CreatePasswordResetMessageAsync(
            "user@test.com", "", null);

        await templateRenderer.Received(1).RenderAsync(
            "PasswordReset",
            "ptBR",
            Arg.Is<object>(model => ModelPropertyEquals(model, "resetUrl", "https://eztrip.com/reset-password")),
            default);
    }

    [Fact]
    public async Task CreateEmailVerificationMessageAsync_ShouldRenderTemplate_WithYear()
    {
        await factory.CreateEmailVerificationMessageAsync(
            "user@test.com", "token", "/home", "John");

        var currentYear = DateTime.UtcNow.Year;
        await templateRenderer.Received(1).RenderAsync(
            "EmailVerification",
            Arg.Any<string>(),
            Arg.Is<object>(model => ModelPropertyEqualsValue(model, "year", currentYear)),
            default);
    }

    [Fact]
    public async Task CreateEmailVerificationResendMessageAsync_ShouldTranslateSubject()
    {
        localizer.Translate(EmailTranslationKeys.VerificationResendSubject, "ptBR")
            .Returns("[EzTrip] Novo link de verificação");

        var result = await factory.CreateEmailVerificationResendMessageAsync(
            "user@test.com", "token", "/home", "John");

        Assert.Equal("[EzTrip] Novo link de verificação", result.Subject);
    }

    [Fact]
    public async Task CreateEmailVerificationResendMessageAsync_ShouldSetBodyPlain()
    {
        localizer.Translate(EmailTranslationKeys.VerificationResendBody, "ptBR")
            .Returns("We received your request to resend.");

        var result = await factory.CreateEmailVerificationResendMessageAsync(
            "user@test.com", "token", "/home", "John");

        Assert.NotNull(result.BodyPlain);
        Assert.Contains("We received your request to resend.", result.BodyPlain);
    }
}
