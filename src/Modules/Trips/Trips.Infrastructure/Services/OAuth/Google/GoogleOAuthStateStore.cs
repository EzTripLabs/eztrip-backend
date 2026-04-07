using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using Trips.Domain.Repositories;
using Trips.Domain.Services.User.Auth.External;

namespace Trips.Infrastructure.Services.OAuth.Google;

public class GoogleOAuthStateStore : IOAuthStateStore
{
	private const string Prefix = "google-oauth:state:";
	private readonly ICacheRepository cacheRepository;

	public GoogleOAuthStateStore(ICacheRepository cacheRepository)
	{
		this.cacheRepository = cacheRepository;
	}

	public async Task<string> CreateAsync(string? redirectTo)
	{
		var state = CreateBase64UrlValue();

		var payload = new OAuthStatePayload
		{
			Nonce = CreateBase64UrlValue(),
			CodeVerifier = CreateBase64UrlValue(),
			RedirectTo = NormalizeRedirectTo(redirectTo),
		};

		await cacheRepository.SetAsync(GetKey(state), payload, TimeSpan.FromMinutes(10));

		return state;
	}

	public Task<OAuthStatePayload?> GetAsync(string state)
		=> cacheRepository.GetAsync<OAuthStatePayload>(GetKey(state));

	public Task RemoveAsync(string state)
		=> cacheRepository.RemoveAsync(GetKey(state));

	public static string CreateCodeChallenge(string codeVerifier)
	{
		var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(codeVerifier));
		return Base64UrlEncode(bytes);
	}

	private static string GetKey(string state) => $"{Prefix}{state}";

	private static string NormalizeRedirectTo(string? redirectTo)
	{
		if (string.IsNullOrWhiteSpace(redirectTo) || redirectTo.StartsWith('/') == false)
			return "/trips";

		return redirectTo;
	}

	private static string CreateBase64UrlValue() => Base64UrlEncode(RandomNumberGenerator.GetBytes(32));

	private static string Base64UrlEncode(byte[] input)
	{
		return Convert.ToBase64String(input)
			.Replace("+", "-")
			.Replace("/", "_")
			.Replace("=", "");
	}
}
