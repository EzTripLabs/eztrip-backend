using EzTrip.Api.Attributes.ParticipantPermission;
using EzTrip.Api.Dtos;
using EzTrip.Api.Dtos.Trips;
using EzTrip.Api.Extensions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Trips.Application.Trips.Commands.AddEvent;
using Trips.Application.Trips.Commands.AddEventParticipants;
using Trips.Application.Trips.Commands.GenerateEvents;
using Trips.Application.Trips.Commands.CreateTrip;
using Trips.Application.Trips.Commands.DeleteEvent;
using Trips.Application.Trips.Commands.RemoveEventParticipant;
using Trips.Application.Trips.Commands.UpdateEvent;
using Trips.Application.Trips.Queries.GetEventsByTripId;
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

	[HttpPost("{tripId:guid}/events/generate")]
	[ParticipantPermission]
	[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(GenerateEventsResponse))]
	[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
	public async Task<IActionResult> GenerateEvents([FromRoute] Guid tripId)
	{
		var userId = User.GetId();
		var command = new GenerateEventsCommand(tripId, userId);
		var result = await mediator.Send(command);

		if (!result.IsSuccess)
			return BadRequest(ErrorResponse.FromResult(result));

		return Ok(new GenerateEventsResponse(result.Data));
	}

	[HttpGet("{tripId:guid}/events")]
	[ParticipantPermission]
	[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(GetEventsResponse))]
	public async Task<IActionResult> GetEvents([FromRoute] Guid tripId)
	{
		var query = new GetEventsByTripIdQuery(tripId);
		var result = await mediator.Send(query);

		return Ok(new GetEventsResponse(result));
	}

	[HttpPost("{tripId:guid}/events")]
	[ParticipantPermission]
	[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(AddEventResponse))]
	[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
	public async Task<IActionResult> AddEvent([FromRoute] Guid tripId, [FromBody] AddEventRequest request)
	{
		var userId = User.GetId();
		var command = new AddEventCommand(
			tripId,
			request.StartAt,
			request.EndAt,
			request.Name,
			request.Address,
			request.Description,
			request.AvgCost,
			userId,
			request.ParticipantIds
		);

		var result = await mediator.Send(command);

		if (!result.IsSuccess)
			return BadRequest(ErrorResponse.FromResult(result));

		return Ok(new AddEventResponse(result.Data));
	}

	[HttpPut("{tripId:guid}/events/{itemId:guid}")]
	[ParticipantPermission]
	[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(AddEventResponse))]
	[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
	public async Task<IActionResult> UpdateEvent(
		[FromRoute] Guid tripId,
		[FromRoute] Guid itemId,
		[FromBody] UpdateEventRequest request)
	{
		var command = new UpdateEventCommand(
			tripId,
			itemId,
			request.StartAt,
			request.EndAt,
			request.Name,
			request.Address,
			request.Description,
			request.AvgCost
		);

		var result = await mediator.Send(command);

		if (!result.IsSuccess)
			return BadRequest(ErrorResponse.FromResult(result));

		return Ok(new AddEventResponse(result.Data));
	}

	[HttpDelete("{tripId:guid}/events/{itemId:guid}")]
	[ParticipantPermission]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
	public async Task<IActionResult> DeleteEvent(
		[FromRoute] Guid tripId,
		[FromRoute] Guid itemId)
	{
		var command = new DeleteEventCommand(tripId, itemId);

		var result = await mediator.Send(command);

		if (!result.IsSuccess)
			return BadRequest(ErrorResponse.FromResult(result));

		return NoContent();
	}

	[HttpPost("{tripId:guid}/events/{eventId:guid}/participants")]
	[ParticipantPermission]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
	public async Task<IActionResult> AddEventParticipants(
		[FromRoute] Guid tripId,
		[FromRoute] Guid eventId,
		[FromBody] AddEventParticipantsRequest request)
	{
		var command = new AddEventParticipantsCommand(tripId, eventId, request.UserIds);

		var result = await mediator.Send(command);

		if (!result.IsSuccess)
			return BadRequest(ErrorResponse.FromResult(result));

		return Ok();
	}

	[HttpDelete("{tripId:guid}/events/{eventId:guid}/participants/{userId:guid}")]
	[ParticipantPermission]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
	public async Task<IActionResult> RemoveEventParticipant(
		[FromRoute] Guid tripId,
		[FromRoute] Guid eventId,
		[FromRoute] Guid userId)
	{
		var command = new RemoveEventParticipantCommand(tripId, eventId, userId);

		var result = await mediator.Send(command);

		if (!result.IsSuccess)
			return BadRequest(ErrorResponse.FromResult(result));

		return NoContent();
	}
}
