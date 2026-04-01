using Shared.Kernel.Abstractions;
using Trips.Domain.Services.User.Auth.External;

namespace Tests.Integration.Fakers;

public class FakeGoogleOAuthService : IOAuthService
{
	public Result<OAuthUserInfo> ExchangeResult { get; set; }
		= Result<OAuthUserInfo>.Success(new OAuthUserInfo(
			"google-subject",
			"google@example.com",
			"Google User",
			"https://lh3.googleusercontent.com/avatar"
		));

	public List<(string Code, OAuthStatePayload State)> ExchangeRequests { get; } = [];

	public string BuildAuthorizationUrl(string state, OAuthStatePayload oauthState)
		=> $"https://accounts.google.com/o/oauth2/v2/auth?state={Uri.EscapeDataString(state)}";

	public Task<Result<OAuthUserInfo>> ExchangeCodeAsync(
		string code,
		OAuthStatePayload oauthState,
		CancellationToken cancellationToken
	)
	{
		ExchangeRequests.Add((code, oauthState));
		return Task.FromResult(ExchangeResult);
	}

	public void Reset()
	{
		ExchangeResult = Result<OAuthUserInfo>.Success(
			new OAuthUserInfo(
				"google-subject",
				"google@example.com",
				"Google User",
				"https://lh3.googleusercontent.com/avatar"
			)
		);
		ExchangeRequests.Clear();
	}
}
