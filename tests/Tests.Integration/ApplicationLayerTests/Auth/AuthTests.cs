using System.Text.RegularExpressions;
using System.Net;
using Tests.Integration.Abstractions;
using Trips.Application.Auth.Commands.ConfirmEmailCommand;
using Trips.Application.Auth.Commands.ForgotPasswordCommand;
using Trips.Application.Auth.Commands.LoginCommand;
using Trips.Application.Auth.Commands.LoginWithGoogleCommand;
using Trips.Application.Auth.Commands.LogoutCommand;
using Trips.Application.Auth.Commands.RefreshCommand;
using Trips.Application.Auth.Commands.RegisterCommand;
using Trips.Application.Auth.Commands.ResendVerificationEmailCommand;
using Trips.Application.Auth.Commands.ResetPasswordCommand;
using Shared.Kernel.Abstractions;
using Trips.Domain.Services.User.Auth.External;

namespace Tests.Integration.ApplicationLayerTests.Auth;

public partial class AuthTests(IntegrationTestWebAppFactory factory) : BaseIntegrationTest(factory)
{
	[Fact]
	public async Task RegisterCommand_ShouldCreateUnverifiedAccount_AndSendVerificationEmail()
	{
		var command = new RegisterCommand(
			Name: "Dev",
			Email: "dev@gmail.com",
			Password: "12345678",
			AfterVerifyEmailRedirectToPath: string.Empty,
			Language: "enUS"
		);

		var result = await Mediator.Send(command);

		Assert.True(result.IsSuccess);

		var account = await UnitOfWork.AccountRepository.FindUniqueByEmail(command.Email);
		Assert.NotNull(account);
		Assert.False(account.IsEmailVerified());
		AssertArgon2Hash(account.PasswordHash);

		Assert.Single(FakeEmailSender.SentMessages);
		Assert.Equal(command.Email, FakeEmailSender.SentMessages[0].To);
		Assert.Contains("token=", FakeEmailSender.SentMessages[0].BodyPlain);
	}

	[Fact]
	public async Task RegisterCommand_ShouldFail_WhenUserWithSameEmailExists()
	{
		var command1 = new RegisterCommand(
			Name: "Dev 1",
			Email: "dev@gmail.com",
			Password: "12345678",
			AfterVerifyEmailRedirectToPath: string.Empty,
			Language: "enUS"
		);

		var command2 = new RegisterCommand(
			Name: "Dev 2",
			Email: "dev@gmail.com",
			Password: "12345678",
			AfterVerifyEmailRedirectToPath: string.Empty,
			Language: "enUS"
		);

		var result1 = await Mediator.Send(command1);
		var result2 = await Mediator.Send(command2);

		Assert.True(result1.IsSuccess);
		Assert.False(result2.IsSuccess);
		Assert.Equal("An account with that email already exists.", result2.Errors?.FirstOrDefault()?.Message);
	}

	[Fact]
	public async Task LoginCommand_ShouldFail_WhenEmailIsNotVerified()
	{
		var loginCommand = new LoginCommand("john@gmail.com", "12345678");

		await Mediator.Send(new RegisterCommand(
			Name: "Dev",
			Email: loginCommand.Email,
			Password: loginCommand.Password,
			AfterVerifyEmailRedirectToPath: string.Empty,
			Language: "enUS"
		));

		var result = await Mediator.Send(loginCommand);

		Assert.False(result.IsSuccess);
		Assert.Equal("Email not verified.", result.Errors?.FirstOrDefault()?.Message);
	}

	[Fact]
	public async Task ConfirmEmailCommand_ShouldAllowLogin_AfterVerification()
	{
		const string email = "john@gmail.com";
		const string password = "12345678";

		await Mediator.Send(new RegisterCommand(
			Name: "Dev",
			Email: email,
			Password: password,
			AfterVerifyEmailRedirectToPath: string.Empty,
			Language: "enUS"
		));

		var token = ExtractToken(FakeEmailSender.SentMessages.Single().BodyPlain);
		var confirmResult = await Mediator.Send(new ConfirmEmailCommand(token));
		var loginResult = await Mediator.Send(new LoginCommand(email, password));

		Assert.True(confirmResult.IsSuccess);
		Assert.True(loginResult.IsSuccess);
		Assert.NotNull(loginResult.Data?.AccessToken);
		Assert.NotNull(loginResult.Data?.RefreshToken);
	}

	[Fact]
	public async Task ResendVerificationEmailCommand_ShouldSendNewVerificationEmail()
	{
		const string email = "john@gmail.com";

		await Mediator.Send(new RegisterCommand(
			Name: "Dev",
			Email: email,
			Password: "12345678",
			AfterVerifyEmailRedirectToPath: string.Empty,
			Language: "enUS"
		));

		var firstToken = ExtractToken(FakeEmailSender.SentMessages.Single().BodyPlain);

		await Mediator.Send(new ResendVerificationEmailCommand(email, string.Empty));

		Assert.Equal(2, FakeEmailSender.SentMessages.Count);

		var secondToken = ExtractToken(FakeEmailSender.SentMessages.Last().BodyPlain);

		Assert.NotEqual(firstToken, secondToken);
	}

	[Fact]
	public async Task LoginCommand_ShouldFail_WhenCredentialsIsIncorrect()
	{
		var loginCommand = new LoginCommand("john@gmail.com", "12345678");
		await Mediator.Send(new RegisterCommand(
			Name: "Dev",
			Email: loginCommand.Email,
			Password: "abcdefgh",
			AfterVerifyEmailRedirectToPath: string.Empty,
			Language: "enUS"
		));

		var token = ExtractToken(FakeEmailSender.SentMessages.Single().BodyPlain);
		await Mediator.Send(new ConfirmEmailCommand(token));

		var result = await Mediator.Send(loginCommand);

		Assert.False(result.IsSuccess);
		Assert.Equal("Invalid credentials.", result.Errors?.FirstOrDefault()?.Message);
	}

	[Fact]
	public async Task LoginCommand_ShouldFail_WhenAccountUsesGoogleSignIn()
	{
		var googleLoginResult = await Mediator.Send(
			new LoginWithGoogleCommand("google-subject", "john@gmail.com", "John", "enUS", "https://lh3.googleusercontent.com/john")
		);

		var result = await Mediator.Send(new LoginCommand("john@gmail.com", "12345678"));

		Assert.True(googleLoginResult.IsSuccess);
		Assert.False(result.IsSuccess);
		Assert.Equal("This account uses Google sign-in. Please continue with Google.", result.Errors?.FirstOrDefault()?.Message);
	}

	[Fact]
	public async Task LoginWithGoogleCommand_ShouldCreateVerifiedAccount_AndSession()
	{
		var command = new LoginWithGoogleCommand("google-subject", "john@gmail.com", "John", "enUS", "https://lh3.googleusercontent.com/john");

		var result = await Mediator.Send(command);

		Assert.True(result.IsSuccess);
		Assert.NotNull(result.Data?.AccessToken);
		Assert.NotNull(result.Data?.RefreshToken);

		var account = await UnitOfWork.AccountRepository.FindUniqueByEmail(command.Email);
		var externalIdentity = await UnitOfWork.ExternalIdentityRepository.FindByProviderAndSubject("google", command.Subject);
		var session = await Mediator.Send(new RefreshCommand(result.Data!.RefreshToken));

		Assert.NotNull(account);
		Assert.True(account.IsEmailVerified());
		Assert.False(account.HasLocalPassword());
		Assert.NotNull(externalIdentity);
		Assert.True(session.IsSuccess);
		Assert.Contains(
			FakeOAuthAvatarSyncService.Invocations,
			invocation => invocation.UserId == result.Data.User.Id && invocation.PictureUrl == command.PictureUrl
		);
	}

	[Fact]
	public async Task LoginWithGoogleCommand_ShouldAuthenticateExistingLinkedUser()
	{
		var firstLogin = await Mediator.Send(
			new LoginWithGoogleCommand("google-subject", "john@gmail.com", "John", "enUS", "https://lh3.googleusercontent.com/john")
		);

		var secondLogin = await Mediator.Send(
			new LoginWithGoogleCommand("google-subject", "john@gmail.com", "John Updated", "ptBR", "https://lh3.googleusercontent.com/john-2")
		);

		Assert.True(firstLogin.IsSuccess);
		Assert.True(secondLogin.IsSuccess);

		var account = await UnitOfWork.AccountRepository.FindUniqueByEmail("john@gmail.com");
		var externalIdentity = await UnitOfWork.ExternalIdentityRepository.FindByProviderAndSubject("google", "google-subject");

		Assert.NotNull(account);
		Assert.NotNull(externalIdentity);
		Assert.Equal(account.UserId, externalIdentity.UserId);
	}

	[Fact]
	public async Task LoginWithGoogleCommand_ShouldFail_WhenLocalAccountWithSameEmailExists()
	{
		await Mediator.Send(new RegisterCommand(
			Name: "Dev",
			Email: "john@gmail.com",
			Password: "12345678",
			AfterVerifyEmailRedirectToPath: string.Empty,
			Language: "enUS"
		));

		var result = await Mediator.Send(
			new LoginWithGoogleCommand("google-subject", "john@gmail.com", "John", "enUS", "https://lh3.googleusercontent.com/john")
		);

		Assert.False(result.IsSuccess);
		Assert.Equal("An account with this email already exists. Please sign in with your password first.", result.Errors?.FirstOrDefault()?.Message);
	}

	[Fact]
	public async Task RefreshCommand_ShouldSuccesfully_WhenRefreshTokenIsValid()
	{
		await Mediator.Send(new RegisterCommand(
			Name: "Dev",
			Email: "john@gmail.com",
			Password: "12345678",
			AfterVerifyEmailRedirectToPath: string.Empty,
			Language: "enUS"
		));
		var verificationToken = ExtractToken(FakeEmailSender.SentMessages.Single().BodyPlain);
		await Mediator.Send(new ConfirmEmailCommand(verificationToken));

		var loginResult = await Mediator.Send(new LoginCommand("john@gmail.com", "12345678"));
		var refreshResult = await Mediator.Send(new RefreshCommand(loginResult.Data?.RefreshToken));

		Assert.True(refreshResult.IsSuccess);
		Assert.NotEqual(loginResult.Data?.RefreshToken, refreshResult.Data?.RefreshToken);
	}

	[Fact]
	public async Task LogoutCommand_ShouldSuccessfully_WhenRefreshTokenExists()
	{
		await Mediator.Send(new RegisterCommand(
			Name: "Dev",
			Email: "john@gmail.com",
			Password: "12345678",
			AfterVerifyEmailRedirectToPath: string.Empty,
			Language: "enUS"
		));
		var verificationToken = ExtractToken(FakeEmailSender.SentMessages.Single().BodyPlain);
		await Mediator.Send(new ConfirmEmailCommand(verificationToken));

		var loginResult = await Mediator.Send(new LoginCommand("john@gmail.com", "12345678"));
		var logoutResult = await Mediator.Send(new LogoutCommand(loginResult.Data?.RefreshToken));
		var refreshResult = await Mediator.Send(new RefreshCommand(loginResult.Data?.RefreshToken));

		Assert.True(logoutResult.IsSuccess);
		Assert.False(refreshResult.IsSuccess);
		Assert.Equal("Invalid refresh token.", refreshResult.Errors?.FirstOrDefault()?.Message);
	}

	[Fact]
	public async Task GoogleCallback_ShouldRedirectWithError_WhenStateIsInvalid()
	{
		var client = Factory.CreateClient(new()
		{
			AllowAutoRedirect = false,
		});

		var response = await client.GetAsync("/auth/google/callback?code=test-code&state=missing-state");

		Assert.Equal(HttpStatusCode.Found, response.StatusCode);
		AssertGoogleCallbackRedirect(
			response,
			"/trips",
			"Google authentication session expired. Please try again."
		);
	}

	[Fact]
	public async Task GoogleCallback_ShouldRedirectWithError_WhenGoogleAuthenticationFails()
	{
		const string state = "google-state";

		FakeGoogleOAuthStateStore.Seed(state, new OAuthStatePayload
		{
			Nonce = "nonce",
			CodeVerifier = "verifier",
			RedirectTo = "/invitation/token-123",
		});
		FakeGoogleOAuthService.ExchangeResult = "Google account email is not verified.";

		var client = Factory.CreateClient(new()
		{
			AllowAutoRedirect = false,
		});

		var response = await client.GetAsync($"/auth/google/callback?code=test-code&state={state}");

		Assert.Equal(HttpStatusCode.Found, response.StatusCode);
		AssertGoogleCallbackRedirect(
			response,
			"/invitation/token-123",
			"Google account email is not verified."
		);
	}

	[Fact]
	public async Task GoogleCallback_ShouldCreateSession_AndRedirectToFrontendCallback()
	{
		const string state = "google-state";

		FakeGoogleOAuthStateStore.Seed(state, new OAuthStatePayload
		{
			Nonce = "nonce",
			CodeVerifier = "verifier",
			RedirectTo = "/invitation/token-123",
		});
		FakeGoogleOAuthService.ExchangeResult = Result<OAuthUserInfo>.Success(
			new OAuthUserInfo("google-subject", "john@gmail.com", "John", "https://lh3.googleusercontent.com/john")
		);

		var client = Factory.CreateClient(new()
		{
			AllowAutoRedirect = false,
		});

		var response = await client.GetAsync($"/auth/google/callback?code=test-code&state={state}");

		Assert.Equal(HttpStatusCode.Found, response.StatusCode);
		AssertGoogleCallbackRedirect(response, "/invitation/token-123");

		var refreshToken = ExtractRefreshToken(response);
		Assert.False(string.IsNullOrWhiteSpace(refreshToken));

		var refreshResult = await Mediator.Send(new RefreshCommand(refreshToken));
		var account = await UnitOfWork.AccountRepository.FindUniqueByEmail("john@gmail.com");
		var externalIdentity = await UnitOfWork.ExternalIdentityRepository.FindByProviderAndSubject("google", "google-subject");

		Assert.True(refreshResult.IsSuccess);
		Assert.NotNull(account);
		Assert.NotNull(externalIdentity);
		Assert.True(account.IsEmailVerified());
		Assert.Contains(
			FakeOAuthAvatarSyncService.Invocations,
			invocation => invocation.UserId == account.UserId && invocation.PictureUrl == "https://lh3.googleusercontent.com/john"
		);
	}

	[Fact]
	public async Task ForgotPassword_AndResetPassword_ShouldUpdatePassword_AndInvalidateSessions()
	{
		const string email = "john@gmail.com";
		const string oldPassword = "12345678";
		const string newPassword = "new-password-123";

		await Mediator.Send(new RegisterCommand(
			Name: "Dev",
			Email: email,
			Password: oldPassword,
			AfterVerifyEmailRedirectToPath: string.Empty,
			Language: "enUS"
		));
		var verificationToken = ExtractToken(FakeEmailSender.SentMessages.Single().BodyPlain);
		await Mediator.Send(new ConfirmEmailCommand(verificationToken));

		var loginResult = await Mediator.Send(new LoginCommand(email, oldPassword));

		await Mediator.Send(new ForgotPasswordCommand(email));

		Assert.Equal(2, FakeEmailSender.SentMessages.Count);

		var resetToken = ExtractToken(FakeEmailSender.SentMessages.Last().BodyPlain);
		var resetResult = await Mediator.Send(new ResetPasswordCommand(resetToken, newPassword));
		var refreshAfterReset = await Mediator.Send(new RefreshCommand(loginResult.Data?.RefreshToken));
		var oldPasswordLogin = await Mediator.Send(new LoginCommand(email, oldPassword));
		var newPasswordLogin = await Mediator.Send(new LoginCommand(email, newPassword));
		var account = await UnitOfWork.AccountRepository.FindUniqueByEmail(email);

		Assert.True(resetResult.IsSuccess);
		Assert.False(refreshAfterReset.IsSuccess);
		Assert.Equal("Invalid refresh token.", refreshAfterReset.Errors?.FirstOrDefault()?.Message);
		Assert.False(oldPasswordLogin.IsSuccess);
		Assert.True(newPasswordLogin.IsSuccess);
		Assert.NotNull(account);
		AssertArgon2Hash(account.PasswordHash);
	}

	[Fact]
	public async Task ResetPasswordCommand_ShouldFail_WhenTokenIsReused()
	{
		const string email = "john@gmail.com";

		await Mediator.Send(new RegisterCommand(
			Name: "Dev",
			Email: email,
			Password: "12345678",
			AfterVerifyEmailRedirectToPath: string.Empty,
			Language: "enUS"
		));
		var verificationToken = ExtractToken(FakeEmailSender.SentMessages.Single().BodyPlain);
		await Mediator.Send(new ConfirmEmailCommand(verificationToken));

		await Mediator.Send(new ForgotPasswordCommand(email));
		var resetToken = ExtractToken(FakeEmailSender.SentMessages.Last().BodyPlain);

		var firstReset = await Mediator.Send(new ResetPasswordCommand(resetToken, "new-password-123"));
		var secondReset = await Mediator.Send(new ResetPasswordCommand(resetToken, "another-password-123"));

		Assert.True(firstReset.IsSuccess);
		Assert.False(secondReset.IsSuccess);
		Assert.Equal("Invalid or expired password reset token.", secondReset.Errors?.FirstOrDefault()?.Message);
	}

	private static string ExtractToken(string body)
	{
		var match = TokenRegex().Match(body);
		Assert.True(match.Success, "Expected token query string in email body.");
		return Uri.UnescapeDataString(match.Groups[1].Value);
	}

	private static string ExtractRefreshToken(HttpResponseMessage response)
	{
		var setCookie = response.Headers.TryGetValues("Set-Cookie", out var values)
			? values.FirstOrDefault(value => value.StartsWith("refreshToken=", StringComparison.Ordinal))
			: null;

		Assert.False(string.IsNullOrWhiteSpace(setCookie));

		var refreshToken = setCookie!
			.Split(';', StringSplitOptions.RemoveEmptyEntries)[0]
			["refreshToken=".Length..];

		return Uri.UnescapeDataString(refreshToken);
	}

	private static void AssertGoogleCallbackRedirect(
		HttpResponseMessage response,
		string redirectTo,
		string? error = null
	)
	{
		Assert.NotNull(response.Headers.Location);

		var location = response.Headers.Location!;
		var queryValues = location.Query.TrimStart('?')
			.Split('&', StringSplitOptions.RemoveEmptyEntries)
			.Select(part => part.Split('=', 2))
			.ToDictionary(
				part => Uri.UnescapeDataString(part[0]),
				part => part.Length > 1 ? Uri.UnescapeDataString(part[1]) : string.Empty
			);

		Assert.Equal("http://localhost/auth/callback", location.GetLeftPart(UriPartial.Path));
		Assert.Equal(redirectTo, queryValues["redirectTo"]);

		if (error is null)
			Assert.False(queryValues.ContainsKey("error"));
		else
			Assert.Equal(error, queryValues["error"]);
	}

	[GeneratedRegex(@"token=([^&\s]+)")]
	private static partial Regex TokenRegex();

	private static void AssertArgon2Hash(string passwordHash)
	{
		Assert.StartsWith("argon2id$", passwordHash, StringComparison.Ordinal);
	}
}
