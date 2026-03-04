using EzTrip.Api.Attributes.ParticipantPermission;
using EzTrip.Api.Dtos;
using EzTrip.Api.Dtos.Trips;
using EzTrip.Api.Extensions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Trips.Application.Trips.Commands.CreateRoadMap;
using Trips.Application.Trips.Commands.CreateTrip;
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
	[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(GetRoadMapResponse))]
	[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
	public async Task<IActionResult> CreateRoadMap([FromRoute] Guid tripId)
	{
		var userId = User.GetId();
		var command = new CreateRoadMapCommand(tripId, userId);
		var result = await mediator.Send(command);

		if (!result.IsSuccess)
			return BadRequest(ErrorResponse.FromResult(result));

		return Ok(new GetRoadMapResponse(result.Data));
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


}
