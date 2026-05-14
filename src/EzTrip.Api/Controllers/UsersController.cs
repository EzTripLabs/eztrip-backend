using EzTrip.Api.Dtos;
using EzTrip.Api.Dtos.User;
using EzTrip.Api.Extensions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Trips.Application.Users.Commands.ChangeLanguage;
using Trips.Application.Users.Commands.DeleteAccount;
using Trips.Application.Users.Commands.UpdateProfile;
using Trips.Domain.Aggregates.User;

namespace EzTrip.Api.Controllers;

[ApiController]
[Authorize]
[Route("users")]
public class UsersController : ControllerBase
{
	private readonly IMediator mediator;

	public UsersController(IMediator mediator) => this.mediator = mediator;

	[HttpPost("change-language")]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
	[ProducesResponseType(StatusCodes.Status500InternalServerError)]
	public async Task<IActionResult> ChangeLanguage([FromBody] ChangeLanguageRequest request)
	{
		var userId = User.GetId();

		var command = new ChangeLanguageCommand(userId, request.Language);

		var result = await mediator.Send(command).ConfigureAwait(false);

		if (!result.IsSuccess)
			return BadRequest(ErrorResponse.FromResult(result));

		return Ok();
	}

	[HttpPut("profile")]
	[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(UserSummary))]
	[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
	[ProducesResponseType(StatusCodes.Status500InternalServerError)]
	public async Task<IActionResult> UpdateProfile([FromBody] UpdateUserProfileRequest request)
	{
		var userId = User.GetId();

		var command = new UpdateUserProfileCommand(
			userId,
			request.Name,
			request.Avatar.ImageTempPath,
			request.Avatar.Color,
			request.Avatar.DeleteImage
		);

		var result = await mediator.Send(command).ConfigureAwait(false);

		if (!result.IsSuccess)
			return BadRequest(ErrorResponse.FromResult(result));

		return Ok(result.Data);
	}

	[HttpDelete("account")]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
	[ProducesResponseType(StatusCodes.Status500InternalServerError)]
	public async Task<IActionResult> DeleteAccount()
	{
		var userId = User.GetId();

		var command = new DeleteAccountCommand(userId);

		var result = await mediator.Send(command).ConfigureAwait(false);

		if (!result.IsSuccess)
			return BadRequest(ErrorResponse.FromResult(result));

		return Ok();
	}
}
