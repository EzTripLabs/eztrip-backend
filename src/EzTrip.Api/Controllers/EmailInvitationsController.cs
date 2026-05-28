using EzTrip.Api.Attributes.ParticipantPermission;
using EzTrip.Api.Dtos;
using EzTrip.Api.Dtos.EmailInvitations;
using EzTrip.Api.Extensions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Trips.Application.Invitations.Commands.AcceptEmailInvitation;
using Trips.Application.Invitations.Commands.RevokeEmailInvitation;
using Trips.Application.Invitations.Commands.SendEmailInvitations;
using Trips.Application.Invitations.Queries.GetEmailInvitations;
using Trips.Application.Invitations.Queries.ValidateEmailInvitation;
using Trips.Domain.ValueObjects;

namespace EzTrip.Api.Controllers;

[ApiController]
public class EmailInvitationsController : ControllerBase
{
    private readonly IMediator mediator;

    public EmailInvitationsController(IMediator mediator) => this.mediator = mediator;

    [HttpPost("trips/{tripId:guid}/invitations/email")]
	[EnableRateLimiting("AuthEmail")]
	[ParticipantPermission(PermissionModule.Invitations.InviteOtherParticipants)]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(SendEmailInvitationsResult))]
	[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType(StatusCodes.Status403Forbidden, Type = typeof(string))]
	[ProducesResponseType(StatusCodes.Status500InternalServerError)]
	public async Task<IActionResult> SendEmailInvitations(
        [FromRoute] Guid tripId,
        [FromBody] SendEmailInvitationsRequest request)
    {
        var participantContext = HttpContext.GetParticipantContext();

        var command = new SendEmailInvitationsCommand(
            participantContext.TripId,
            participantContext.UserId,
            request.Emails
        );

        var result = await mediator.Send(command).ConfigureAwait(false);

        if (!result.IsSuccess)
            return BadRequest(ErrorResponse.FromResult(result));

        return Ok(result.Data);
    }

    [HttpGet("trips/{tripId:guid}/invitations/email")]
    [ParticipantPermission(PermissionModule.Invitations.InviteOtherParticipants)]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IReadOnlyList<EmailInvitationItemResponse>))]
	[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType(StatusCodes.Status403Forbidden, Type = typeof(string))]
	[ProducesResponseType(StatusCodes.Status500InternalServerError)]
	public async Task<IActionResult> GetEmailInvitations([FromRoute] Guid tripId)
    {
        var query = new GetEmailInvitationsQuery(tripId);

        var result = await mediator.Send(query).ConfigureAwait(false);

        if (!result.IsSuccess)
            return BadRequest(ErrorResponse.FromResult(result));

        return Ok(result.Data);
    }

    [HttpPost("trips/{tripId:guid}/invitations/email/{invitationId:guid}/revoke")]
    [ParticipantPermission(PermissionModule.Invitations.InviteOtherParticipants)]
    [ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType(StatusCodes.Status403Forbidden, Type = typeof(string))]
	[ProducesResponseType(StatusCodes.Status500InternalServerError)]
	public async Task<IActionResult> RevokeEmailInvitation(
        [FromRoute] Guid tripId,
        [FromRoute] Guid invitationId)
    {
        var participantContext = HttpContext.GetParticipantContext();

        var command = new RevokeEmailInvitationCommand(
            tripId,
            invitationId,
            participantContext.UserId
        );

        var result = await mediator.Send(command).ConfigureAwait(false);

        if (!result.IsSuccess)
            return BadRequest(ErrorResponse.FromResult(result));

        return Ok();
    }

    [HttpGet("email-invitations/{token}")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ValidateEmailInvitationResponse))]
	[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType(StatusCodes.Status403Forbidden, Type = typeof(string))]
	[ProducesResponseType(StatusCodes.Status500InternalServerError)]
	public async Task<IActionResult> ValidateEmailInvitation([FromRoute] string token)
    {
        var query = new ValidateEmailInvitationQuery(token);

        var result = await mediator.Send(query).ConfigureAwait(false);

        if (!result.IsSuccess || result.Data is null)
            return BadRequest(ErrorResponse.FromResult(result));

        var data = result.Data;

        var response = new ValidateEmailInvitationResponse(
            data.Trip,
            data.Email,
            data.IsAccepted,
            data.IsExpired
        );

        return Ok(response);
    }

    [HttpPost("email-invitations/{token}/accept")]
    [Authorize]
	[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(AcceptEmailInvitationResponse))]
	[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType(StatusCodes.Status403Forbidden, Type = typeof(string))]
	[ProducesResponseType(StatusCodes.Status500InternalServerError)]
	public async Task<IActionResult> AcceptEmailInvitation([FromRoute] string token)
    {
        var userId = User.GetId();

        var command = new AcceptEmailInvitationCommand(token, userId);

        var result = await mediator.Send(command).ConfigureAwait(false);

        if (!result.IsSuccess)
            return BadRequest(ErrorResponse.FromResult(result));

        return Ok(result.Data);
    }
}
