using EzTrip.Api.Dtos;
using EzTrip.Api.Dtos.Auth;
using MediatR;
using Microsoft.AspNetCore.Mvc;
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
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
	public async Task<IActionResult> Register([FromBody] RegisterRequest request)
	{
		var command = new RegisterCommand(request.Name, request.Email, request.Password);

		var result = await mediator.Send(command).ConfigureAwait(false);

		if (!result.IsSuccess)
			return BadRequest(ErrorResponse.FromResult(result));

		return Ok();
	}

	[HttpPost("login")]
	[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(AuthResponse))]
	[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
	public async Task<IActionResult> Login([FromBody] LoginRequest request)
	{
		var command = new LoginCommand(request.Email, request.Password);

		var result = await mediator.Send(command).ConfigureAwait(false);

		if (!result.IsSuccess)
			return BadRequest(ErrorResponse.FromResult(result));

		Response.Cookies.Append("refreshToken", result?.Data?.RefreshToken, BuildRefreshTokenCookieOptions());

		return Ok(new AuthResponse(result.Data.AccessToken, result.Data.User));
	}

	[HttpPost("refresh")]
	[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(AuthResponse))]
	[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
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

		return Ok(new AuthResponse(result.Data.AccessToken, result.Data.User));
	}

	[HttpPost("logout")]
	[ProducesResponseType(StatusCodes.Status200OK)]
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
