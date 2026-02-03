using EzTrip.Api.Attributes.ParticipantPermission;
using EzTrip.Api.Dtos;
using EzTrip.Api.Dtos.Trips;
using EzTrip.Api.Extensions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Trips.Application.Trips.Commands.CreateTrip;
using Trips.Application.Trips.Queries.GetTripById;
using Trips.Application.Trips.Queries.GetTrips;
using Trips.Domain.Entities.Trip;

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

	[HttpGet("{tripId}")]
	[Authorize]
	//[ParticipantPermission]
	[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(TripSummary))]
	public async Task<IActionResult> GetById([FromRoute] Guid tripId)
	{
		// TODO: Melhorar a segurança deste endpoint para validar se o usuário participa da viagem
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
}
