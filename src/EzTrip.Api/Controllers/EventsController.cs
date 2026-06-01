using EzTrip.Api.Attributes.ParticipantPermission;
using EzTrip.Api.Dtos;
using EzTrip.Api.Dtos.Events;
using EzTrip.Api.Extensions;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Trips.Application.Events.Commands.AddEvent;
using Trips.Application.Events.Commands.AddEventParticipants;
using Trips.Application.Events.Commands.DeleteEvent;
using Trips.Application.Events.Commands.GenerateEvents;
using Trips.Application.Events.Commands.RemoveEventParticipant;
using Trips.Application.Events.Commands.UpdateEvent;
using Trips.Application.Events.Queries.GetEventDetails;
using Trips.Application.Events.Queries.GetEventsByTripId;
using Trips.Domain.ValueObjects;

namespace EzTrip.Api.Controllers;

[ApiController]
[Route("trips/{tripId:guid}/events")]
public class EventsController : ControllerBase
{
	private readonly IMediator mediator;

	public EventsController(IMediator mediator)
	{
		this.mediator = mediator;
	}

	[HttpGet]
	[ParticipantPermission]
	[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(GetEventsResponse))]
	[ProducesResponseType(StatusCodes.Status403Forbidden)]
	[ProducesResponseType(StatusCodes.Status500InternalServerError)]
	public async Task<IActionResult> GetEvents([FromRoute] Guid tripId)
	{
		var query = new GetEventsByTripIdQuery(tripId);

		var result = await mediator.Send(query);

		return Ok(new GetEventsResponse(result));
	}

	[HttpGet("{eventId:guid}")]
	[ParticipantPermission]
	[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(GetEventDetailsResponse))]
	[ProducesResponseType(StatusCodes.Status403Forbidden)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	[ProducesResponseType(StatusCodes.Status500InternalServerError)]
	public async Task<IActionResult> GetEventDetails(
		[FromRoute] Guid tripId,
		[FromRoute] Guid eventId
	)
	{
		var userId = User.GetId();

		var query = new GetEventDetailsQuery(tripId, eventId, userId);

		var result = await mediator.Send(query);

		if (result is null)
			return NotFound("Event not found");

		return Ok(GetEventDetailsResponse.FromResult(result));
	}

	[HttpPost("generate")]
	[EnableRateLimiting("AiGeneration")]
	[ParticipantPermission(PermissionModule.Events.Add)]
	[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(GenerateEventsResponse))]
	[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
	public async Task<IActionResult> GenerateEvents(
		[FromRoute] Guid tripId,
		[FromBody] GenerateEventsRequest request
	)
	{
		var userId = User.GetId();

		var command = new GenerateEventsCommand(
			TripId: tripId,
			RequestedBy: userId,
			StartAt: request.StartAt,
			EndAt: request.EndAt,
			EventsPerDay: request.EventsPerDay,
			EventTypes: request.EventTypes?.ToList() ?? []
		);

		var result = await mediator.Send(command);

		if (!result.IsSuccess)
			return BadRequest(ErrorResponse.FromResult(result));

		return Ok(new GenerateEventsResponse(result.Data));
	}

	[HttpPost]
	[ParticipantPermission(PermissionModule.Events.Add)]
	[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(AddEventResponse))]
	[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
	[ProducesResponseType(StatusCodes.Status403Forbidden)]
	[ProducesResponseType(StatusCodes.Status500InternalServerError)]
	public async Task<IActionResult> AddEvent(
		[FromRoute] Guid tripId,
		[FromBody] AddEventRequest request
	)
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
			request.ActivityType,
			userId,
			request.ParticipantIds
		);

		var result = await mediator.Send(command);

		if (!result.IsSuccess)
			return BadRequest(ErrorResponse.FromResult(result));

		return Ok(new AddEventResponse(result.Data));
	}

	[HttpPut("{eventId:guid}")]
	[ParticipantPermission]
	[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(UpdateEventResponse))]
	[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
	[ProducesResponseType(StatusCodes.Status403Forbidden)]
	[ProducesResponseType(StatusCodes.Status500InternalServerError)]
	public async Task<IActionResult> UpdateEvent(
		[FromRoute] Guid tripId,
		[FromRoute] Guid eventId,
		[FromBody] UpdateEventRequest request
	)
	{
		var userId = User.GetId();

		var command = new UpdateEventCommand(
			tripId,
			eventId,
			userId,
			request.StartAt,
			request.EndAt,
			request.Name,
			request.Address,
			request.Description,
			request.AvgCost,
			request.ActivityType
		);

		var result = await mediator.Send(command);

		if (!result.IsSuccess)
			return BadRequest(ErrorResponse.FromResult(result));

		return Ok(new AddEventResponse(result.Data));
	}

	[HttpDelete("{eventId:guid}")]
	[ParticipantPermission]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
	[ProducesResponseType(StatusCodes.Status403Forbidden)]
	[ProducesResponseType(StatusCodes.Status500InternalServerError)]
	public async Task<IActionResult> DeleteEvent(
		[FromRoute] Guid tripId,
		[FromRoute] Guid eventId
	)
	{
		var userId = User.GetId();

		var command = new DeleteEventCommand(tripId, eventId, userId);

		var result = await mediator.Send(command);

		if (!result.IsSuccess)
			return BadRequest(ErrorResponse.FromResult(result));

		return Ok();
	}

	[HttpPost("{eventId:guid}/participants")]
	[ParticipantPermission]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
	[ProducesResponseType(StatusCodes.Status403Forbidden)]
	[ProducesResponseType(StatusCodes.Status500InternalServerError)]
	public async Task<IActionResult> AddEventParticipants(
		[FromRoute] Guid tripId,
		[FromRoute] Guid eventId,
		[FromBody] AddEventParticipantsRequest request
	)
	{
		var userId = User.GetId();
		var participantContext = HttpContext.GetParticipantContext();
		var canManage = participantContext.HasPermission([new Permission(PermissionModule.Events.Add, PermissionValue.True)]);

		var command = new AddEventParticipantsCommand(tripId, eventId, userId, canManage, request.UserIds);

		var result = await mediator.Send(command);

		if (!result.IsSuccess)
			return BadRequest(ErrorResponse.FromResult(result));

		return Ok();
	}

	[HttpDelete("{eventId:guid}/participants/{userId:guid}")]
	[ParticipantPermission]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
	[ProducesResponseType(StatusCodes.Status403Forbidden)]
	[ProducesResponseType(StatusCodes.Status500InternalServerError)]
	public async Task<IActionResult> RemoveEventParticipant(
		[FromRoute] Guid tripId,
		[FromRoute] Guid eventId,
		[FromRoute] Guid userId
	)
	{
		var requesterId = User.GetId();
		var participantContext = HttpContext.GetParticipantContext();
		var canManage = participantContext.HasPermission([new Permission(PermissionModule.Events.Add, PermissionValue.True)]);

		var command = new RemoveEventParticipantCommand(tripId, eventId, userId, requesterId, canManage);

		var result = await mediator.Send(command);

		if (!result.IsSuccess)
			return BadRequest(ErrorResponse.FromResult(result));

		return Ok();
	}
}
