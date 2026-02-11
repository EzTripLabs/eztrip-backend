using EzTrip.Api.Attributes.ParticipantPermission;
using EzTrip.Api.Dtos;
using EzTrip.Api.Extensions;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Trips.Application.Participants.Commands.RemoveParticipant;

namespace EzTrip.Api.Controllers;

[ApiController]
[Route("trips/{tripId:guid}/participants")]
public class ParticipantsController : ControllerBase
{
	private readonly IMediator mediator;

	public ParticipantsController(IMediator mediator) => this.mediator = mediator;

	[HttpPut("{participantId:guid}/remove")]
	[ParticipantPermission]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
	[ProducesResponseType(StatusCodes.Status403Forbidden, Type = typeof(string))]
	public async Task<IActionResult> CreateInvitationLink(
		[FromRoute] Guid tripId,
		[FromRoute] Guid participantId
	)
	{
		var requesterContext = HttpContext.GetParticipantContext();

		if (requesterContext.IsAdmin is false)
			return Forbid("Only admin can remove a participant.");

		var command = new RemoveParticipantCommand(
			requesterContext.TripId,
			requesterContext.UserId,
			participantId
		);

		var result = await mediator.Send(command).ConfigureAwait(false);

		if (!result.IsSuccess)
			return BadRequest(ErrorResponse.FromResult(result));

		return Ok();
	}
}
