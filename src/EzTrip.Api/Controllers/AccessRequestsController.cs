using EzTrip.Api.Attributes.ParticipantPermission;
using EzTrip.Api.Dtos;
using EzTrip.Api.Extensions;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Trips.Application.AccessRequests.Commands.AcceptAccessRequest;
using Trips.Application.AccessRequests.Commands.RejectAccessRequest;
using Trips.Application.AccessRequests.Queries.FindAccessRequests;
using Trips.Domain.Aggregates.Trip.Invitation;
using Trips.Domain.ValueObjects;

namespace EzTrip.Api.Controllers;

[ApiController]
[Route("trips/{tripId:guid}/access-requests")]
public class AccessRequestsController : ControllerBase
{
	private readonly IMediator mediator;

	public AccessRequestsController(IMediator mediator) => this.mediator = mediator;

	[HttpGet]
	[ParticipantPermission(PermissionModule.Invitations.AcceptInvitations)]
	[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<AccessRequestSummary>))]
	public async Task<IActionResult> Get([FromRoute] Guid tripId)
	{
		var participantContext = HttpContext.GetParticipantContext();

		var query = new FindAccessRequestsQuery(
			participantContext.TripId
		);

		var result = await mediator.Send(query).ConfigureAwait(false);

		return Ok(result);
	}

	[HttpPut("{accessRequestId:guid}/accept")]
	[ParticipantPermission(PermissionModule.Invitations.AcceptInvitations)]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
	public async Task<IActionResult> Accept(
		[FromRoute] Guid tripId,
		[FromRoute] Guid accessRequestId
	)
	{
		var participantContext = HttpContext.GetParticipantContext();

		var command = new AcceptAccessRequestCommand(
			accessRequestId,
			ReviewerId: participantContext.UserId
		);

		var result = await mediator.Send(command).ConfigureAwait(false);

		if (!result.IsSuccess)
			return BadRequest(ErrorResponse.FromResult(result));

		return Ok();
	}

	[HttpPut("{accessRequestId:guid}/reject")]
	[ParticipantPermission(PermissionModule.Invitations.AcceptInvitations)]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
	public async Task<IActionResult> Reject(
		[FromRoute] Guid tripId,
		[FromRoute] Guid accessRequestId
	)
	{
		var participantContext = HttpContext.GetParticipantContext();

		var command = new RejectAccessRequestCommand(
			accessRequestId,
			ReviewerId: participantContext.UserId
		);

		var result = await mediator.Send(command).ConfigureAwait(false);

		if (!result.IsSuccess)
			return BadRequest(ErrorResponse.FromResult(result));

		return Ok();
	}
}
