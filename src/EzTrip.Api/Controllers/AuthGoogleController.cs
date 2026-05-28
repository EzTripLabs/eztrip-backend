using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Shared.Kernel.Settings;
using Trips.Application.Auth.Commands.LoginWithGoogleCommand;
using Trips.Domain.Services.User.Auth.External;

namespace EzTrip.Api.Controllers;

[ApiController]
[Route("auth/google")]
[EnableRateLimiting("Auth")]
public class AuthGoogleController : ControllerBase
{
	private readonly IMediator mediator;
	private readonly IOAuthService googleOAuthService;
	private readonly IOAuthStateStore googleOAuthStateStore;
	private readonly GoogleOAuthSettings googleOAuthSettings;
	private readonly UrlSettings urlSettings;

	public AuthGoogleController(
		IMediator mediator,
		IOAuthService googleOAuthService,
		IOAuthStateStore googleOAuthStateStore,
		AppSettings appSettings
	)
	{
		this.mediator = mediator;
		this.googleOAuthService = googleOAuthService;
		this.googleOAuthStateStore = googleOAuthStateStore;
		googleOAuthSettings = appSettings.GoogleOAuthSettings;
		urlSettings = appSettings.UrlSettings;
	}

	[HttpGet("start")]
	[ProducesResponseType(StatusCodes.Status302Found)]
	public async Task<IActionResult> StartGoogleSignIn([FromQuery] string? redirectTo)
	{
		var state = await googleOAuthStateStore.CreateAsync(redirectTo);
		var oauthState = await googleOAuthStateStore.GetAsync(state);

		if (oauthState is null)
			return Redirect(BuildGoogleFrontendCallbackUrl("/trips", "Google authentication session expired. Please try again."));

		var authorizationUrl = googleOAuthService.BuildAuthorizationUrl(state, oauthState);

		return Redirect(authorizationUrl);
	}

	[HttpGet("callback")]
	[ProducesResponseType(StatusCodes.Status302Found)]
	public async Task<IActionResult> GoogleCallback(
		[FromQuery] string? code,
		[FromQuery] string? state,
		[FromQuery] string? error,
		CancellationToken cancellationToken
	)
	{
		OAuthStatePayload? oauthState = null;

		if (!string.IsNullOrWhiteSpace(state))
		{
			oauthState = await googleOAuthStateStore.GetAsync(state);

			if (oauthState is not null)
				await googleOAuthStateStore.RemoveAsync(state);
		}

		if (!string.IsNullOrWhiteSpace(error))
			return Redirect(BuildGoogleFrontendCallbackUrl(
				oauthState?.RedirectTo,
				"Unable to authenticate with Google."
			));

		if (oauthState is null)
			return Redirect(BuildGoogleFrontendCallbackUrl(
				"/trips",
				"Google authentication session expired. Please try again."
			));

		if (string.IsNullOrWhiteSpace(code))
			return Redirect(BuildGoogleFrontendCallbackUrl(
				oauthState.RedirectTo,
				"Unable to authenticate with Google."
			));

		var googleResult = await googleOAuthService
			.ExchangeCodeAsync(code, oauthState, cancellationToken);

		if (!googleResult.IsSuccess || googleResult.Data is null)
			return Redirect(BuildGoogleFrontendCallbackUrl(
				oauthState.RedirectTo,
				googleResult.Errors?.FirstOrDefault()?.Message ?? "Unable to authenticate with Google."
			));

		var language = GetNormalizedLanguage(Request.Headers.AcceptLanguage.ToString());

		var loginResult = await mediator.Send(
			new LoginWithGoogleCommand(
				googleResult.Data.Subject,
				googleResult.Data.Email,
				googleResult.Data.Name,
				language,
				googleResult.Data.PictureUrl
			),
			cancellationToken
		);

		if (!loginResult.IsSuccess)
			return Redirect(BuildGoogleFrontendCallbackUrl(
				oauthState.RedirectTo,
				loginResult.Errors?.FirstOrDefault()?.Message ?? "Unable to authenticate with Google."
			));

		Response.Cookies.Append("refreshToken", loginResult.Data!.RefreshToken, BuildRefreshTokenCookieOptions());

		return Redirect(BuildGoogleFrontendCallbackUrl(oauthState.RedirectTo));
	}

	private static CookieOptions BuildRefreshTokenCookieOptions()
	{
		bool isProd = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Production";

		return new CookieOptions
		{
			HttpOnly = true,
			Secure = isProd,
			SameSite = isProd ? SameSiteMode.Strict : SameSiteMode.Lax,
			Expires = DateTime.UtcNow.AddDays(7)
		};
	}

	private static string GetNormalizedLanguage(string? acceptLanguage)
	{
		if (string.IsNullOrWhiteSpace(acceptLanguage))
			return "ptBR";

		// Possivel formato: ex. "pt-BR,pt;q=0.9,en-US;q=0.8" → "pt-BR"
		var lang = acceptLanguage.Split(',')[0].Trim().ToLowerInvariant();

		// Normaliza "pt", "pt-br", "pt-pt"
		if (lang.StartsWith("pt"))
			return "ptBR";

		// Normaliza qualquer inglês: "en", "en-us", "en-gb", "en-au"
		if (lang.StartsWith("en"))
			return "enUS";

		return "ptBR";
	}

	private string BuildGoogleFrontendCallbackUrl(string? redirectTo, string? error = null)
	{
		var baseUrl = $"{urlSettings.FrontendOrigin}{googleOAuthSettings.FrontendCallbackPath}";
		var uriBuilder = new UriBuilder(baseUrl);
		var query = new List<string>();

		if (!string.IsNullOrWhiteSpace(redirectTo))
			query.Add($"redirectTo={Uri.EscapeDataString(redirectTo)}");

		if (!string.IsNullOrWhiteSpace(error))
			query.Add($"error={Uri.EscapeDataString(error)}");

		uriBuilder.Query = string.Join("&", query);

		return uriBuilder.Uri.ToString();
	}
}
