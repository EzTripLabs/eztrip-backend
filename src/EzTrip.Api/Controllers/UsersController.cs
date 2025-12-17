using EzTrip.Api.Dtos;
using EzTrip.Api.Dtos.User;
using EzTrip.Api.Extensions;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Trips.Application.Users.Commands.ChangeLanguage;

namespace EzTrip.Api.Controllers;

[ApiController]
[Route("users")]
public class UsersController : ControllerBase
{
	private readonly IMediator mediator;

	public UsersController(IMediator mediator) => this.mediator = mediator;

	[HttpPost("change-language")]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
	public async Task<IActionResult> Register([FromBody] ChangeLanguageRequest request)
	{
		var userId = User.GetId();

		var command = new ChangeLanguageCommand(userId, request.Language);

		var result = await mediator.Send(command).ConfigureAwait(false);

		if (!result.IsSuccess)
			return BadRequest(ErrorResponse.FromResult(result));

		return Ok();
	}
}
