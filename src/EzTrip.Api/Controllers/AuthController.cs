using EzTrip.Api.Dtos.Auth;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Trips.Application.Abstractions;
using Trips.Application.Auth.Commands.LoginCommand;
using Trips.Application.Auth.Commands.LogoutCommand;
using Trips.Application.Auth.Commands.RefreshCommand;
using Trips.Application.Auth.Commands.RegisterCommand;

namespace EzTrip.Api.Controllers;

[ApiController]
[Route("auth")]
public class AuthController : ControllerBase
{
	private readonly IMediator mediator;

	public AuthController(IMediator mediator) => this.mediator = mediator;

	[HttpPost("register")]
	[ProducesDefaultResponseType(typeof(Result<Guid>))]
	public async Task<IActionResult> Register([FromBody] RegisterRequest request)
	{
		var command = new RegisterCommand(request.Name, request.Email, request.Password);

		var result = await mediator.Send(command).ConfigureAwait(false);

		if (!result.IsSuccess)
			return BadRequest(result);

		return Ok(result);
	}

	[HttpPost("login")]
	[ProducesDefaultResponseType(typeof(Result<AuthResponse>))]
	public async Task<IActionResult> Login([FromBody] LoginRequest request)
	{
		var command = new LoginCommand(request.Email, request.Password);

		var result = await mediator.Send(command).ConfigureAwait(false);

		if (!result.IsSuccess)
			return BadRequest(result);

		Response.Cookies.Append("refreshToken", result?.Data?.RefreshToken, BuildRefreshTokenCookieOptions());

		return Ok(new AuthResponse(result.Data.AccessToken, result.Data.User));
	}

	[HttpPost("refresh")]
	[ProducesDefaultResponseType(typeof(Result<AuthResponse>))]
	public async Task<IActionResult> Refresh()
	{
		var refreshToken = Request.Cookies["refreshToken"];

		if (string.IsNullOrWhiteSpace(refreshToken))
			return Unauthorized(Result.Failure("Missing refresh token"));

		var command = new RefreshCommand(refreshToken);
		var result = await mediator.Send(command).ConfigureAwait(false);

		if (!result.IsSuccess)
			return Unauthorized(result);

		Response.Cookies.Append("refreshToken", result?.Data?.RefreshToken, BuildRefreshTokenCookieOptions());

		return Ok(new AuthResponse(result.Data.AccessToken, result.Data.User));
	}

	[HttpPost("logout")]
	public async Task<IActionResult> Logout()
	{
		var refreshToken = Request.Cookies["refreshToken"];

		if (string.IsNullOrEmpty(refreshToken))
			return BadRequest(Result.Failure("No refresh token found"));

		var command = new LogoutCommand(refreshToken);
		var result = await mediator.Send(command).ConfigureAwait(false);

		// Sempre apaga o cookie local
		Response.Cookies.Delete("refreshToken");

		if (!result.IsSuccess)
			return BadRequest(result);

		return Ok();
	}

	private CookieOptions BuildRefreshTokenCookieOptions()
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
}
