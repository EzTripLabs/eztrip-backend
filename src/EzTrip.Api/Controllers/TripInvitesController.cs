using EzTrip.Api.Attributes.ParticipantPermission;
using EzTrip.Api.Dtos;
using EzTrip.Api.Extensions;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Trips.Application.Invites.Commands.CreateInviteLink;
using Trips.Domain.ValueObjects;

namespace EzTrip.Api.Controllers;

[ApiController]
[Route("trips/{tripId:guid}/invites")]
public class TripInvitesController : ControllerBase
{
	private readonly IMediator mediator;

	public TripInvitesController(IMediator mediator) => this.mediator = mediator;

	[HttpPost("link")]
	[ParticipantPermission(PermissionModule.Invites.InviteOtherParticipants)]
	[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CreateInviteLinkResult))]
	[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
	public async Task<IActionResult> CreateInviteLink([FromRoute] Guid tripId)
	{
		var participantContext = HttpContext.GetParticipantContext();

		var command = new CreateInviteLinkCommand(
			participantContext.TripId,
			participantContext.UserId,
			ExpiresAt: DateTime.UtcNow.AddHours(2)
		);

		var result = await mediator.Send(command).ConfigureAwait(false);

		if (!result.IsSuccess)
			return BadRequest(ErrorResponse.FromResult(result));

		return Ok(result.Data);
	}
}
