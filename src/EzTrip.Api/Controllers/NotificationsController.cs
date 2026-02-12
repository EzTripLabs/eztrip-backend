using EzTrip.Api.Attributes.ParticipantPermission;
using EzTrip.Api.Dtos;
using EzTrip.Api.Dtos.Notifications;
using EzTrip.Api.Extensions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Trips.Application.Notifications.Commands.MarkAllNotificationsAsRead;
using Trips.Application.Notifications.Commands.MarkNotificationAsRead;
using Trips.Application.Notifications.Queries.FindTripNotifications;
using Trips.Domain.Entities.User.Notification;

namespace EzTrip.Api.Controllers;

[ApiController]
[Route("trips/{tripId:guid}/notifications")]
public class NotificationsController : ControllerBase
{
	private readonly IMediator mediator;

	public NotificationsController(IMediator mediator) => this.mediator = mediator;

	[HttpGet]
	[ParticipantPermission]
	[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(GetNotificationsResponse))]
	[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
	public async Task<IActionResult> Get(
		[FromRoute] Guid tripId,
		[FromQuery] int page = 1,
		[FromQuery] int pageSize = 30,
		[FromQuery] NotificationStatus? status = null
	)
	{
		var participantContext = HttpContext.GetParticipantContext();

		var query = new FindTripNotificationsQuery(
			participantContext.UserId,
			participantContext.TripId,
			page,
			pageSize,
			status
		);

		var result = await mediator.Send(query).ConfigureAwait(false);

		return Ok(new GetNotificationsResponse(result.Notifications, result.UnreadCount));
	}

	[HttpPut("{notificationId:guid}/read")]
	[Authorize]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
	public async Task<IActionResult> MarkAsRead([FromRoute] Guid tripId, [FromRoute] Guid notificationId)
	{
		var userId = HttpContext.GetUserId();

		var command = new MarkNotificationAsReadCommand(userId, notificationId);

		var result = await mediator.Send(command).ConfigureAwait(false);

		if (!result.IsSuccess)
			return BadRequest(ErrorResponse.FromResult(result));

		return Ok();
	}

	[HttpPut("read-all")]
	[Authorize]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
	public async Task<IActionResult> MarkAllAsRead([FromRoute] Guid tripId)
	{
		var userId = HttpContext.GetUserId();

		var command = new MarkAllNotificationsAsReadCommand(userId);

		var result = await mediator.Send(command).ConfigureAwait(false);

		if (!result.IsSuccess)
			return BadRequest(ErrorResponse.FromResult(result));

		return Ok();
	}
}
