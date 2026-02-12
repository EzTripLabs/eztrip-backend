using EzTrip.Api.Attributes.ParticipantPermission;
using EzTrip.Api.Dtos;
using EzTrip.Api.Dtos.Trips;
using EzTrip.Api.Extensions;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Trips.Application.Participants.Commands.RemoveParticipant;
using Trips.Domain.Repositories;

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
	public async Task<IActionResult> GetPermissions(
		[FromRoute] Guid tripId,
		[FromRoute] Guid participantId,
		[FromServices] IUnitOfWork unitOfWork
	)
	{
		var participantContext = HttpContext.GetParticipantContext();

		var permissions = participantId == participantContext.UserId
			? participantContext.Permissions
			: await unitOfWork.ParticipantRepository.FindPermissions(tripId, participantId);

		var permissionsDictionary = new Dictionary<string, string>(
			participantContext.Permissions.Select(p => new KeyValuePair<string, string>(p.Module, p.Value))
		);

		var response = new GetParticipantPermissionsResponse(
			participantContext.IsAdmin,
			permissionsDictionary
		);

		return Ok(response);
	}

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
