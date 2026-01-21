using EzTrip.Api.Dtos;
using EzTrip.Api.Extensions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Trips.Application.Invites.Queries.ValidateInviteLink;
using Trips.Application.Trips.Queries.GetTripById;
using Trips.Domain.Entities.Trip;

namespace EzTrip.Api.Controllers;

[ApiController]
[Route("invite-links")]
public class InviteLinksController : ControllerBase
{
	private readonly IMediator mediator;

	public InviteLinksController(IMediator mediator) => this.mediator = mediator;

	[HttpGet("{token}")]
	[Authorize]
	[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(TripSummary))]
	[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
	public async Task<IActionResult> ValidateInviteLink([FromRoute] string token)
	{
		var userId = User.GetId();

		var validateInviteLinkQuery = new ValidateInviteLinkQuery(token);

		var validateInviteLinkQueryResult = await mediator.Send(validateInviteLinkQuery);

		if (!validateInviteLinkQueryResult.IsSuccess)
		{
			return BadRequest(ErrorResponse.FromResult(validateInviteLinkQueryResult));
		}

		var tripId = validateInviteLinkQueryResult.Data;

		var getTripByIdQuery = new GetTripByIdQuery(userId, tripId);

		var tripSummary = await mediator.Send(getTripByIdQuery);

		return Ok(tripSummary);
	}

	[HttpPost("{token}/request-access")]
	[Authorize]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
	public async Task<IActionResult> RequestAccess([FromRoute] string token)
	{
		return Ok();
	}
}
