using EzTrip.Api.Dtos.Auth;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Trips.Application.Abstractions;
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
}
