using Shared.Kernel.Abstractions;

namespace Trips.Domain.Services.User.Auth.External;

public interface IOAuthService
{
	public string BuildAuthorizationUrl(string state, OAuthStatePayload oauthState);
	public Task<Result<OAuthUserInfo>> ExchangeCodeAsync(
		string code,
		OAuthStatePayload oauthState,
		CancellationToken cancellationToken
	);
}

public sealed record OAuthUserInfo(
	string Subject,
	string Email,
	string Name,
	string? PictureUrl
);
