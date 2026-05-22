using System.Net.Http.Headers;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Shared.Kernel.Abstractions;
using Shared.Kernel.Settings;
using Trips.Domain.Services.User.Auth.External;

namespace Trips.Infrastructure.Services.OAuth.Google;

public class GoogleOAuthService : IOAuthService
{
	private const string AuthorizationEndpoint = "https://accounts.google.com/o/oauth2/v2/auth";
	private const string TokenEndpoint = "https://oauth2.googleapis.com/token";
	private const string TokenInfoEndpoint = "https://oauth2.googleapis.com/tokeninfo";

	private readonly HttpClient httpClient;
	private readonly GoogleOAuthSettings settings;
	private readonly UrlSettings urlSettings;
	private readonly ILogger<GoogleOAuthService> logger;

	public GoogleOAuthService(
		HttpClient httpClient,
		AppSettings appSettings,
		ILogger<GoogleOAuthService> logger
	)
	{
		this.httpClient = httpClient;
		this.logger = logger;
		settings = appSettings.GoogleOAuthSettings;
		urlSettings = appSettings.UrlSettings;
	}

	public string BuildAuthorizationUrl(string state, OAuthStatePayload oauthState)
	{
		var redirectUri = $"{urlSettings.FullApiBaseUrl}{settings.CallbackPath}";

		var queryParams = new Dictionary<string, string?>
		{
			["client_id"] = settings.ClientId,
			["redirect_uri"] = redirectUri,
			["response_type"] = "code",
			["scope"] = "openid email profile",
			["state"] = state,
			["nonce"] = oauthState.Nonce,
			["code_challenge"] = GoogleOAuthStateStore.CreateCodeChallenge(oauthState.CodeVerifier),
			["code_challenge_method"] = "S256",
			["access_type"] = "offline",
			["prompt"] = "select_account",
		};

		return BuildUrlWithQueryString(AuthorizationEndpoint, queryParams);
	}

	public async Task<Result<OAuthUserInfo>> ExchangeCodeAsync(
		string code,
		OAuthStatePayload oauthState,
		CancellationToken cancellationToken
	)
	{
		var redirectUri = $"{urlSettings.FullApiBaseUrl}{settings.CallbackPath}";

		using var response = await httpClient.PostAsync(
			TokenEndpoint,
			new FormUrlEncodedContent(new Dictionary<string, string>
			{
				["code"] = code,
				["client_id"] = settings.ClientId,
				["client_secret"] = settings.ClientSecret,
				["redirect_uri"] = redirectUri,
				["grant_type"] = "authorization_code",
				["code_verifier"] = oauthState.CodeVerifier,
			}),
			cancellationToken
		);

		if (!response.IsSuccessStatusCode)
		{
			logger.LogWarning("Google token exchange failed with status code {StatusCode}", response.StatusCode);

			return "Unable to authenticate with Google.";
		}

		var tokenResponse = await ReadJsonAsync<GoogleTokenResponse>(response, cancellationToken);

		if (string.IsNullOrWhiteSpace(tokenResponse?.id_token))
			return "Unable to authenticate with Google.";

		return await ValidateIdTokenAsync(tokenResponse.id_token, oauthState.Nonce, cancellationToken);
	}

	private async Task<Result<OAuthUserInfo>> ValidateIdTokenAsync(
		string idToken,
		string expectedNonce,
		CancellationToken cancellationToken
	)
	{
		httpClient.DefaultRequestHeaders.Accept.Clear();
		httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

		var tokenInfoUrl = BuildUrlWithQueryString(
			TokenInfoEndpoint,
			new Dictionary<string, string?>
			{
				["id_token"] = idToken
			}
		);

		using var response = await httpClient.GetAsync(tokenInfoUrl, cancellationToken);

		if (!response.IsSuccessStatusCode)
		{
			logger.LogWarning("Google token validation failed with status code {StatusCode}", response.StatusCode);

			return "Unable to authenticate with Google.";
		}

		var tokenInfo = await ReadJsonAsync<GoogleTokenInfoResponse>(response, cancellationToken);

		if (tokenInfo is null)
			return "Unable to authenticate with Google.";

		if (tokenInfo.aud != settings.ClientId)
			return "Unable to authenticate with Google.";

		if (string.Equals(tokenInfo.nonce, expectedNonce, StringComparison.Ordinal) == false)
			return "Google authentication session expired. Please try again.";

		if (string.Equals(tokenInfo.email_verified, "true", StringComparison.OrdinalIgnoreCase) == false)
			return "Google account email is not verified.";

		if (string.IsNullOrWhiteSpace(tokenInfo.sub) || string.IsNullOrWhiteSpace(tokenInfo.email))
			return "Unable to authenticate with Google.";

		return Result<OAuthUserInfo>.Success(new OAuthUserInfo(
			tokenInfo.sub,
			tokenInfo.email,
			tokenInfo.name,
			tokenInfo.picture
		));
	}

	private static async Task<T?> ReadJsonAsync<T>(HttpResponseMessage response, CancellationToken cancellationToken)
	{
		await using (var stream = await response.Content.ReadAsStreamAsync(cancellationToken))
		{
			return await JsonSerializer.DeserializeAsync<T>(stream, cancellationToken: cancellationToken);
		}
	}

	private static string BuildUrlWithQueryString(string baseUrl, IReadOnlyDictionary<string, string?> queryParams)
	{
		var serialized = queryParams
			.Where(pair => string.IsNullOrWhiteSpace(pair.Value) == false)
			.Select(pair => $"{Uri.EscapeDataString(pair.Key)}={Uri.EscapeDataString(pair.Value!)}");

		return $"{baseUrl}?{string.Join("&", serialized)}";
	}
}

public class GoogleTokenResponse
{
	public string? id_token { get; set; }
}

public class GoogleTokenInfoResponse
{
	public string? iss { get; set; }
	public string? azp { get; set; }
	public string? aud { get; set; }
	public string? sub { get; set; }
	public string? email { get; set; }
	public string? email_verified { get; set; }
	public string? at_hash { get; set; }
	public string? nonce { get; set; }
	public string? name { get; set; }
	public string? picture { get; set; }
	public string? given_name { get; set; }
	public string? iat { get; set; }
	public string? exp { get; set; }
}
