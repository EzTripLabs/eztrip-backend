using EzTrip.Api.Dtos;
using EzTrip.Api.Dtos.Trip;
using EzTrip.Api.Dtos.Trips;
using EzTrip.Api.Extensions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Trips.Application.Trips.Commands.CreateTrip;

namespace EzTrip.Api.Controllers;

[ApiController]
[Route("trips")]
public class TripsController : ControllerBase
{
	private readonly IMediator mediator;

	public TripsController(IMediator mediator) => this.mediator = mediator;

	[HttpGet("private")]
	[Authorize]
	public IActionResult GetPrivate()
	{
		var userId = User.GetId();
		var userName = User.GetName();
		var userEmail = User.GetEmail();

		return Ok(new { message = "Acesso autorizado ✅", userId, userName, userEmail });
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
