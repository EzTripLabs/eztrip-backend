using EzTrip.Api.Attributes.ParticipantPermission;
using EzTrip.Api.Dtos;
using EzTrip.Api.Dtos.Participants;
using EzTrip.Api.Dtos.Permissions;
using EzTrip.Api.Dtos.Trips;
using EzTrip.Api.Extensions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Trips.Application.Participants.Commands.SetParticipantBudget;
using Trips.Application.Trips.Commands.CreateTrip;
using Trips.Application.Trips.Commands.DeleteTrip;
using Trips.Application.Trips.Commands.UpdateTrip;
using Trips.Application.Trips.Commands.UpdateTripPermissions;
using Trips.Application.Trips.Queries.FindTripPermissions;
using Trips.Application.Trips.Queries.GetTripById;
using Trips.Application.Trips.Queries.GetTrips;
using Trips.Domain.Aggregates.Trip;
using Trips.Domain.ValueObjects;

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
	[ProducesResponseType(StatusCodes.Status403Forbidden, Type = typeof(string))]
	[ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
	[ProducesResponseType(StatusCodes.Status500InternalServerError)]
	public async Task<IActionResult> GetById([FromRoute] Guid tripId)
	{
		var query = new GetTripByIdQuery(tripId, User.GetId());

		var result = await mediator.Send(query);

		if (result is null)
			return NotFound("Trip not found");

		return Ok(result);
	}

	[HttpPost]
	[Authorize]
	[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CreateTripResponse))]
	[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
	[ProducesResponseType(StatusCodes.Status500InternalServerError)]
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

	[HttpPut("{tripId:guid}")]
	[ParticipantPermission(PermissionModule.Trip.Edit)]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
	[ProducesResponseType(StatusCodes.Status403Forbidden, Type = typeof(string))]
	[ProducesResponseType(StatusCodes.Status500InternalServerError)]
	public async Task<IActionResult> UpdateTrip([FromRoute] Guid tripId, [FromBody] UpdateTripRequest request)
	{
		var command = new UpdateTripCommand(
			tripId,
			request.Name,
			request.Destination,
			request.StartAt,
			request.EndAt
		);

		var result = await mediator.Send(command).ConfigureAwait(false);

		if (!result.IsSuccess)
			return BadRequest(ErrorResponse.FromResult(result));

		return Ok();
	}

	[HttpPut("{tripId:guid}/budget")]
	[ParticipantPermission(PermissionModule.Expenses.Add)]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
	[ProducesResponseType(StatusCodes.Status403Forbidden, Type = typeof(string))]
	[ProducesResponseType(StatusCodes.Status500InternalServerError)]
	public async Task<IActionResult> SetBudget([FromRoute] Guid tripId, [FromBody] SetParticipantBudgetRequest request)
	{
		var command = new SetParticipantBudgetCommand(tripId, User.GetId(), request.Amount, request.Currency);

		var result = await mediator.Send(command).ConfigureAwait(false);

		if (!result.IsSuccess)
			return BadRequest(ErrorResponse.FromResult(result));

		return Ok();
	}

	[HttpDelete("{tripId:guid}")]
	[ParticipantPermission]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
	[ProducesResponseType(StatusCodes.Status403Forbidden, Type = typeof(string))]
	[ProducesResponseType(StatusCodes.Status500InternalServerError)]
	public async Task<IActionResult> DeleteTrip([FromRoute] Guid tripId)
	{
		var userId = User.GetId();

		var command = new DeleteTripCommand(
			TripId: tripId,
			RequesterUserId: userId
		);

		var result = await mediator.Send(command).ConfigureAwait(false);

		if (!result.IsSuccess)
			return BadRequest(ErrorResponse.FromResult(result));

		return Ok();
	}

	[HttpGet("{tripId:guid}/permissions")]
	[ParticipantPermission]
	[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(GetTripPermissionsResponse))]
	[ProducesResponseType(StatusCodes.Status403Forbidden, Type = typeof(string))]
	[ProducesResponseType(StatusCodes.Status500InternalServerError)]
	public async Task<IActionResult> GetTripPermissions([FromRoute] Guid tripId)
	{
		var query = new FindTripPermissionsQuery(tripId);

		var result = await mediator.Send(query);

		return Ok(new GetTripPermissionsResponse(result));
	}

	[HttpPut("{tripId:guid}/permissions")]
	[ParticipantPermission]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
	[ProducesResponseType(StatusCodes.Status403Forbidden, Type = typeof(ErrorResponse))]
	[ProducesResponseType(StatusCodes.Status500InternalServerError)]
	public async Task<IActionResult> UpdateTripPermissions(
		[FromRoute] Guid tripId,
		[FromBody] UpdateTripPermissionsRequest request
	)
	{
		var requesterContext = HttpContext.GetParticipantContext();

		if (requesterContext.IsAdmin is false)
		{
			return StatusCode(
				StatusCodes.Status403Forbidden,
				new ErrorResponse("Only admin can change trip default permissions.")
			);
		}

		var command = new UpdateTripPermissionsCommand(
			tripId,
			request.Permissions,
			request.ApplyToAllParticipants,
			request.ParticipantIds
		);

		await mediator.Send(command);

		return Ok();
	}
}
