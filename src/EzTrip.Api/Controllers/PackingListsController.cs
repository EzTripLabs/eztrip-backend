using EzTrip.Api.Attributes.ParticipantPermission;
using EzTrip.Api.Dtos;
using EzTrip.Api.Dtos.PackingLists;
using EzTrip.Api.Extensions;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Trips.Application.PackingList.Commands.ExecutePackingListPatchOperation;
using Trips.Application.PackingList.Queries.FindPackingList;
using Trips.Domain.Aggregates.Trip.PackingList;

namespace EzTrip.Api.Controllers;

[ApiController]
[Route("trips/{tripId:guid}/packing-lists")]
public class PackingListController : ControllerBase
{
	private readonly IMediator mediator;

	public PackingListController(IMediator mediator)
	{
		this.mediator = mediator;
	}

	[HttpGet]
	[ParticipantPermission]
	[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(PackingListSummary))]
	public async Task<IActionResult> Get([FromRoute] Guid tripId)
	{
		var participantContext = HttpContext.GetParticipantContext();

		var query = new FindPackingListQuery(
			participantContext.TripId,
			participantContext.UserId
		);

		var result = await mediator.Send(query);

		return Ok(result);
	}

	[HttpPatch]
	[ParticipantPermission]
	[ProducesResponseType(
		StatusCodes.Status200OK,
		Type = typeof(ExecutePackingListPatchOperationCommandResponse)
	)]
	[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
	public async Task<IActionResult> Patch(
		[FromRoute] Guid tripId,
		[FromBody] PatchPackingListRequest request
	)
	{
		var participantContext = HttpContext.GetParticipantContext();

		var command = new ExecutePackingListPatchOperationCommand(
			participantContext.TripId,
			participantContext.UserId,
			request.BaseVersion,
			request.Operations
		);

		var result = await mediator.Send(command);

		if (!result.IsSuccess)
			return BadRequest(ErrorResponse.FromResult(result));

		return Ok(result.Data);
	}
}
