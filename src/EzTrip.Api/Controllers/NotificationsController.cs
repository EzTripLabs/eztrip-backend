using EzTrip.Api.Dtos;
using EzTrip.Api.Extensions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Trips.Application.Abstractions;
using Trips.Domain.Entities.User.Notification;
using Trips.Domain.Repositories;

namespace EzTrip.Api.Controllers;

[ApiController]
[Route("trips/{tripId:guid}/notifications")]
public class NotificationsController : ControllerBase
{
	private readonly IMediator mediator;

	public NotificationsController(IMediator mediator) => this.mediator = mediator;

	[HttpGet]
	[Authorize] // TODO: Acho que a segurança aqui está fraca
	[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<NotificationDto>))]
	[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
	public async Task<IActionResult> Get(
		[FromRoute] Guid tripId,
		[FromQuery] NotificationStatus? status,
		[FromServices] IUnitOfWork unitOfWork
	)
	{
		var participantContext = HttpContext.GetParticipantContext();

		var notifications = await unitOfWork.NotificationRepository.FindByUserIdAndTripId(
			participantContext.UserId,
			participantContext.TripId,
			status
		);

		return Ok(notifications);
	}
}
