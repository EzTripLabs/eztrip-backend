using EzTrip.Api.Attributes.ParticipantPermission;
using EzTrip.Api.Dtos;
using EzTrip.Api.Dtos.Participants;
using EzTrip.Api.Dtos.Permissions;
using EzTrip.Api.Extensions;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Trips.Application.Participants.Commands.RemoveParticipant;
using Trips.Application.Participants.Commands.SetParticipantBudget;
using Trips.Application.Participants.Commands.UpdatePermissions;
using Trips.Application.Participants.Queries.FindParticipantPermissions;
using Trips.Application.Participants.Queries.GetParticipantBudget;
using Trips.Domain.Aggregates.Trip.Participant;

namespace EzTrip.Api.Controllers;

[ApiController]
[Route("trips/{tripId:guid}/participants")]
public class ParticipantsController : ControllerBase
{
	private readonly IMediator mediator;

	public ParticipantsController(IMediator mediator) => this.mediator = mediator;

	[HttpGet("{participantId:guid}/permissions")]
	[ParticipantPermission]
	[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(GetParticipantPermissionsResponse))]
	[ProducesResponseType(StatusCodes.Status403Forbidden, Type = typeof(ErrorResponse))]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	[ProducesResponseType(StatusCodes.Status500InternalServerError)]
	public async Task<IActionResult> GetPermissions(
		[FromRoute] Guid tripId,
		[FromRoute] Guid participantId
	)
	{
		var requesterContext = HttpContext.GetParticipantContext();

		if (requesterContext.IsAdmin is false && requesterContext.UserId != participantId)
		{
			return StatusCode(
				StatusCodes.Status403Forbidden,
				new ErrorResponse("Only admin can inspect another participant permissions.")
			);
		}

		var query = new FindParticipantPermissionsQuery(tripId, participantId);

		var result = await mediator.Send(query);

		if (result is null)
			return NotFound("Participant not found.");

		var response = new GetParticipantPermissionsResponse(
			result.IsAdmin,
			result.Permissions
		);

		return Ok(response);
	}

	[HttpPut("{participantId:guid}/remove")]
	[ParticipantPermission]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
	[ProducesResponseType(StatusCodes.Status403Forbidden, Type = typeof(ErrorResponse))]
	[ProducesResponseType(StatusCodes.Status500InternalServerError)]
	public async Task<IActionResult> RemoveParticipant(
		[FromRoute] Guid tripId,
		[FromRoute] Guid participantId
	)
	{
		var requesterContext = HttpContext.GetParticipantContext();

		if (requesterContext.IsAdmin is false)
		{
			return StatusCode(
				StatusCodes.Status403Forbidden,
				new ErrorResponse("Only admin can remove a participant.")
			);
		}

		var command = new RemoveParticipantCommand(
			requesterContext.TripId,
			requesterContext.UserId,
			participantId
		);

		var result = await mediator.Send(command);

		if (!result.IsSuccess)
			return BadRequest(ErrorResponse.FromResult(result));

		return Ok();
	}

	[HttpPut("{participantId:guid}/permissions")]
	[ParticipantPermission]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
	[ProducesResponseType(StatusCodes.Status403Forbidden, Type = typeof(ErrorResponse))]
	[ProducesResponseType(StatusCodes.Status500InternalServerError)]
	public async Task<IActionResult> UpdatePermissions(
		[FromRoute] Guid tripId,
		[FromRoute] Guid participantId,
		[FromBody] UpdateParticipantPermissionsRequest request
	)
	{
		var requesterContext = HttpContext.GetParticipantContext();

		if (requesterContext.IsAdmin is false)
		{
			return StatusCode(
				StatusCodes.Status403Forbidden,
				new ErrorResponse("Only admin can change participant permissions.")
			);
		}

		var command = new UpdatePermissionsCommand(tripId, participantId, request.Permissions);

		await mediator.Send(command);

		return Ok();
	}

	#region Budget

	[HttpGet("me/budget")]
	[ParticipantPermission]
	[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ParticipantBudgetSummary))]
	[ProducesResponseType(StatusCodes.Status403Forbidden, Type = typeof(string))]
	[ProducesResponseType(StatusCodes.Status500InternalServerError)]
	public async Task<IActionResult> GetBudget([FromRoute] Guid tripId)
	{
		var query = new GetParticipantBudgetQuery(tripId, User.GetId());

		var result = await mediator.Send(query);

		return Ok(result);
	}

	[HttpPut("me/budget")]
	[ParticipantPermission]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
	[ProducesResponseType(StatusCodes.Status403Forbidden, Type = typeof(string))]
	[ProducesResponseType(StatusCodes.Status500InternalServerError)]
	public async Task<IActionResult> SetBudget([FromRoute] Guid tripId, [FromBody] SetParticipantBudgetRequest request)
	{
		var command = new SetParticipantBudgetCommand(tripId, User.GetId(), request.Amount, request.Currency);

		var result = await mediator.Send(command).ConfigureAwait(false);

		if (!result.IsSuccess)
			return BadRequest(ErrorResponse.FromResult(result));

		return Ok();
	}

	#endregion
}
