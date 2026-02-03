using EzTrip.Api.Attributes.ParticipantPermission;
using EzTrip.Api.Dtos;
using EzTrip.Api.Extensions;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Trips.Application.Invitations.Commands.CreateInvitationLink;
using Trips.Domain.ValueObjects;

namespace EzTrip.Api.Controllers;

[ApiController]
[Route("trips/{tripId:guid}/invitations")]
public class TripInvitationsController : ControllerBase
{
	private readonly IMediator mediator;

	public TripInvitationsController(IMediator mediator) => this.mediator = mediator;

	[HttpPost("link")]
	[ParticipantPermission(PermissionModule.Invitations.InviteOtherParticipants)]
	[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CreateInvitationLinkResult))]
	[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
	public async Task<IActionResult> CreateInvitationLink([FromRoute] Guid tripId)
	{
		// TODO: IMPLEMENTAR UM CACHE COM TTL DE 2HRS PARA OS LINKS (TRIP:USER:
		var participantContext = HttpContext.GetParticipantContext();

		var command = new CreateInvitationLinkCommand(
			participantContext.TripId,
			participantContext.UserId,
			ExpiresAt: DateTime.UtcNow.AddHours(2)
		);

		var result = await mediator.Send(command).ConfigureAwait(false);

		if (!result.IsSuccess)
			return BadRequest(ErrorResponse.FromResult(result));

		return Ok(result.Data);
	}

	// TODO: ENDPOINT COM UMA ESTRATEGIA DE NOTIFICAÇÃO GENERICA PARA EXIBIR AS SOLICITAÇÕES DE ACESSO

	// TODO: IMPLEMENTAR TODA A ESTRUTURA COM O SIGNALR PARA ATUALIZAÇÕES EM TEMPO REAL
}
