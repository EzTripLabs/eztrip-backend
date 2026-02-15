using EzTrip.Api.Dtos;
using EzTrip.Api.Dtos.InvitationLinks;
using EzTrip.Api.Extensions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Trips.Application.AccessRequests.Commands.RequestAccess;
using Trips.Application.Invitations.Queries.ValidateInvitationLink;
using Trips.Application.Trips.Queries.GetTripById;

namespace EzTrip.Api.Controllers;

[ApiController]
[Route("invitation-links")]
public class InvitationLinksController : ControllerBase
{
	private readonly IMediator mediator;

	public InvitationLinksController(IMediator mediator) => this.mediator = mediator;

	[HttpGet("{token}")]
	[AllowAnonymous]
	[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ValidateInvitationLinkResponse))]
	[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
	public async Task<IActionResult> ValidateInvitationLink([FromRoute] string token)
	{
		var userId = HttpContext.GetUserId();

		var validateInvitationLinkQuery = new ValidateInvitationLinkQuery(token);

		var validateInvitationLinkQueryResult = await mediator.Send(validateInvitationLinkQuery);

		if (!validateInvitationLinkQueryResult.IsSuccess)
		{
			return BadRequest(ErrorResponse.FromResult(validateInvitationLinkQueryResult));
		}

		var invitationLink = validateInvitationLinkQueryResult.Data;

		if(invitationLink is null)
		{
			return BadRequest(ErrorResponse.FromResult(validateInvitationLinkQueryResult));
		}

		var getTripByIdQuery = new GetTripByIdQuery(invitationLink.TripId);

		var tripSummary = await mediator.Send(getTripByIdQuery);

		return Ok(new ValidateInvitationLinkResponse(tripSummary, userId));
	}

	[HttpPost("{token}/request-access")]
	[Authorize]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
	public async Task<IActionResult> RequestAccess([FromRoute] string token)
	{
		var validateInvitationLinkQuery = new ValidateInvitationLinkQuery(token);

		var validateInvitationLinkQueryResult = await mediator.Send(validateInvitationLinkQuery);

		if (!validateInvitationLinkQueryResult.IsSuccess)
		{
			return BadRequest(ErrorResponse.FromResult(validateInvitationLinkQueryResult));
		}

		var invitationLink = validateInvitationLinkQueryResult.Data;

		var userId = User.GetId();

		var requestAccessCommand = new RequestAccessCommand(userId, invitationLink);

		var requestAccessCommandResult = await mediator.Send(requestAccessCommand);

		if (!requestAccessCommandResult.IsSuccess)
		{
			return BadRequest(ErrorResponse.FromResult(requestAccessCommandResult));
		}

		return Ok();
	}
}
