using EzTrip.Api.Attributes.ParticipantPermission;
using EzTrip.Api.Dtos;
using EzTrip.Api.Dtos.Trips;
using EzTrip.Api.Extensions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Trips.Application.Trips.Commands.AddRoadMapItem;
using Trips.Application.Trips.Commands.CreateRoadMap;
using Trips.Application.Trips.Commands.CreateTrip;
using Trips.Application.Trips.Commands.DeleteRoadMapItem;
using Trips.Application.Trips.Commands.UpdateRoadMapItem;
using Trips.Application.Trips.Queries.GetRoadMapByTripId;
using Trips.Application.Trips.Queries.GetTripById;
using Trips.Application.Trips.Queries.GetTrips;
using Trips.Domain.Aggregates.Trip;

namespace EzTrip.Api.Controllers;

[ApiController]
[Route("trips")]
public class TripsController : ControllerBase
{
	private readonly IMediator mediator;

	public TripsController(IMediator mediator) => this.mediator = mediator;

	[HttpGet]
	[Authorize]
	[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(GetTripsResponse))]
	public async Task<IActionResult> Get()
	{
		var userId = User.GetId();

		var query = new GetTripsQuery(userId);

		var result = await mediator.Send(query);

		return Ok(new GetTripsResponse(result));
	}

	[HttpGet("{tripId:guid}")]
	[ParticipantPermission]
	[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(TripSummary))]
	public async Task<IActionResult> GetById([FromRoute] Guid tripId)
	{
		var query = new GetTripByIdQuery(tripId);

		var result = await mediator.Send(query);

		if (result is null)
			return NotFound("Trip not found");

		return Ok(result);
	}

	[HttpPost]
	[Authorize]
	[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CreateTripResponse))]
	[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
	public async Task<IActionResult> CreateTrip([FromBody] CreateTripRequest request)
	{
		var userId = User.GetId();

		var command = new CreateTripCommand(
			userId,
			request.Name,
			request.Destination,
			request.StartAt,
			request.EndAt,
			request.Permissions
		);

		var result = await mediator.Send(command).ConfigureAwait(false);

		if (!result.IsSuccess)
			return BadRequest(ErrorResponse.FromResult(result));

		return Ok(new CreateTripResponse(result.Data));
	}

	[HttpPost("{tripId:guid}/roadmap")]
	[ParticipantPermission]
	[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CreateRoadMapResponse))]
	[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
	public async Task<IActionResult> CreateRoadMap([FromRoute] Guid tripId)
	{
		var userId = User.GetId();
		var command = new CreateRoadMapCommand(tripId, userId);
		var result = await mediator.Send(command);

		if (!result.IsSuccess)
			return BadRequest(ErrorResponse.FromResult(result));

		return Ok(new CreateRoadMapResponse(result.Data));
	}

	[HttpGet("{tripId:guid}/roadmap")]
	[ParticipantPermission]
	[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(GetRoadMapResponse))]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	public async Task<IActionResult> GetRoadMap([FromRoute] Guid tripId)
	{
		var query = new GetRoadMapByTripIdQuery(tripId);
		var result = await mediator.Send(query);

		if (result is null)
			return NotFound("RoadMap not found");

		return Ok(new GetRoadMapResponse(result));
	}

	[HttpPost("{tripId:guid}/roadmap/items")]
	[ParticipantPermission]
	[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(AddRoadMapItemResponse))]
	[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
	public async Task<IActionResult> AddRoadMapItem([FromRoute] Guid tripId, [FromBody] AddRoadMapItemRequest request)
	{
		var command = new AddRoadMapItemCommand(
			tripId,
			request.Date,
			request.Name,
			request.ExpectedTime,
			request.Address,
			request.Description,
			request.AvgCost
		);

		var result = await mediator.Send(command);

		if (!result.IsSuccess)
			return BadRequest(ErrorResponse.FromResult(result));

		return Ok(new AddRoadMapItemResponse(result.Data));
	}

	[HttpPut("{tripId:guid}/roadmap/items/{itemId:guid}")]
	[ParticipantPermission]
	[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(AddRoadMapItemResponse))]
	[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
	public async Task<IActionResult> UpdateRoadMapItem(
		[FromRoute] Guid tripId,
		[FromRoute] Guid itemId,
		[FromBody] UpdateRoadMapItemRequest request)
	{
		var command = new UpdateRoadMapItemCommand(
			tripId,
			itemId,
			request.Date,
			request.Name,
			request.ExpectedTime,
			request.Address,
			request.Description,
			request.AvgCost
		);

		var result = await mediator.Send(command);

		if (!result.IsSuccess)
			return BadRequest(ErrorResponse.FromResult(result));

		return Ok(new AddRoadMapItemResponse(result.Data));
	}

	[HttpDelete("{tripId:guid}/roadmap/items/{itemId:guid}")]
	[ParticipantPermission]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
	public async Task<IActionResult> DeleteRoadMapItem(
		[FromRoute] Guid tripId,
		[FromRoute] Guid itemId)
	{
		var command = new DeleteRoadMapItemCommand(tripId, itemId);

		var result = await mediator.Send(command);

		if (!result.IsSuccess)
			return BadRequest(ErrorResponse.FromResult(result));

		return NoContent();
	}
}
