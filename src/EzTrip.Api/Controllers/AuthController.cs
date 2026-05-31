using EzTrip.Api.Dtos;
using EzTrip.Api.Dtos.Auth;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Trips.Application.Auth.Commands.ConfirmEmailCommand;
using Trips.Application.Auth.Commands.ForgotPasswordCommand;
using Trips.Application.Auth.Commands.LoginCommand;
using Trips.Application.Auth.Commands.LogoutCommand;
using Trips.Application.Auth.Commands.RefreshCommand;
using Trips.Application.Auth.Commands.RegisterCommand;
using Trips.Application.Auth.Commands.ResendVerificationEmailCommand;
using Trips.Application.Auth.Commands.ResetPasswordCommand;
using Trips.Domain.Aggregates.User;

namespace EzTrip.Api.Controllers;

[ApiController]
[Route("auth")]
[EnableRateLimiting("Auth")]
public class AuthController : ControllerBase
{
	private readonly IMediator mediator;

	public AuthController(IMediator mediator) => this.mediator = mediator;

	[HttpPost("register")]
	[EnableRateLimiting("AuthEmail")]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
	[ProducesResponseType(StatusCodes.Status500InternalServerError)]
	public async Task<IActionResult> Register([FromBody] RegisterRequest request)
	{
		var acceptLanguage = Request.Headers.AcceptLanguage.ToString();

		var language = GetNormalizedLanguage(acceptLanguage);

		var command = new RegisterCommand(
			request.Name,
			request.Email,
			request.Password,
			request.AfterVerifyEmailRedirectToPath,
			language
		);

		var result = await mediator.Send(command).ConfigureAwait(false);

		if (!result.IsSuccess)
			return BadRequest(ErrorResponse.FromResult(result));

		return Ok();
	}

	[HttpPost("verify-email/confirm")]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
	[ProducesResponseType(StatusCodes.Status500InternalServerError)]
	public async Task<IActionResult> ConfirmEmail([FromBody] ConfirmEmailRequest request)
	{
		var command = new ConfirmEmailCommand(request.Token);

		var result = await mediator.Send(command).ConfigureAwait(false);

		if (!result.IsSuccess)
			return BadRequest(ErrorResponse.FromResult(result));

		return Ok();
	}

	[HttpPost("verify-email/resend")]
	[EnableRateLimiting("AuthEmail")]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status500InternalServerError)]
	public async Task<IActionResult> ResendVerificationEmail([FromBody] ResendVerificationEmailRequest request)
	{
		var command = new ResendVerificationEmailCommand(
			request.Email,
			request.AfterVerifyEmailRedirectToPath
		);

		await mediator.Send(command).ConfigureAwait(false);

		return Ok();
	}

	[HttpPost("login")]
	[EnableRateLimiting("AuthStrict")]
	[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(AuthResponse))]
	[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
	[ProducesResponseType(StatusCodes.Status500InternalServerError)]
	public async Task<IActionResult> Login([FromBody] LoginRequest request)
	{
		var command = new LoginCommand(request.Email, request.Password);

		var result = await mediator.Send(command).ConfigureAwait(false);

		if (!result.IsSuccess)
			return BadRequest(ErrorResponse.FromResult(result));

		Response.Cookies.Append("refreshToken", result?.Data?.RefreshToken, BuildRefreshTokenCookieOptions());

		return Ok(new AuthResponse(
			result.Data.AccessToken,
			new UserSummary(result.Data.User)
		));
	}

	[HttpPost("forgot-password")]
	[EnableRateLimiting("AuthEmail")]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status500InternalServerError)]
	public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request)
	{
		var command = new ForgotPasswordCommand(request.Email);

		await mediator.Send(command).ConfigureAwait(false);

		return Ok();
	}

	[HttpPost("reset-password")]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
	[ProducesResponseType(StatusCodes.Status500InternalServerError)]
	public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
	{
		var command = new ResetPasswordCommand(request.Token, request.NewPassword);

		var result = await mediator.Send(command).ConfigureAwait(false);

		if (!result.IsSuccess)
			return BadRequest(ErrorResponse.FromResult(result));

		return Ok();
	}

	[HttpPost("refresh")]
	[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(AuthResponse))]
	[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
	[ProducesResponseType(StatusCodes.Status500InternalServerError)]
	public async Task<IActionResult> Refresh()
	{
		var refreshToken = Request.Cookies["refreshToken"];

		if (string.IsNullOrWhiteSpace(refreshToken))
			return Unauthorized();

		var command = new RefreshCommand(refreshToken);
		var result = await mediator.Send(command).ConfigureAwait(false);

		if (!result.IsSuccess)
			return Unauthorized();

		Response.Cookies.Append("refreshToken", result?.Data?.RefreshToken, BuildRefreshTokenCookieOptions());

		return Ok(new AuthResponse(
			result.Data.AccessToken,
			new UserSummary(result.Data.User)
		));
	}

	[HttpPost("logout")]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status500InternalServerError)]
	public async Task<IActionResult> Logout()
	{
		var refreshToken = Request.Cookies["refreshToken"];

		Response.Cookies.Delete("refreshToken");

		if (string.IsNullOrWhiteSpace(refreshToken) == false)
		{
			var command = new LogoutCommand(refreshToken);

			await mediator.Send(command).ConfigureAwait(false);
		}

		return Ok();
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
}
