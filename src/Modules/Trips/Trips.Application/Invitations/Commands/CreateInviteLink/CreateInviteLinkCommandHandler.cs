using MediatR;
using Microsoft.Extensions.Logging;
using Trips.Application.Abstractions;
using Trips.Domain.Entities.Trip.Invitations;
using Trips.Domain.Repositories;
using Trips.Domain.Services.Trip.Invitations;
using Trips.Domain.ValueObjects;

namespace Trips.Application.Invitations.Commands.CreateInvitationLink;

public class CreateInvitationLinkCommandHandler : CommandHandler<CreateInvitationLinkCommand, CreateInvitationLinkResult>
{
	private readonly InvitationLinkGenerator invitationLinkGenerator;

	public CreateInvitationLinkCommandHandler(
		ILogger logger,
		IUnitOfWork unitOfWork,
		IMediator mediator,
		InvitationLinkGenerator invitationLinkGenerator
	)
		: base(logger, unitOfWork, mediator)
	{
		this.invitationLinkGenerator = invitationLinkGenerator;
	}

	public override async Task<Result<CreateInvitationLinkResult>> Handle(CreateInvitationLinkCommand request, CancellationToken cancellationToken)
	{
		var trip = await UnitOfWork.TripRepository.FindById(request.TripId);

		if (trip is null)
			return "Trip not found";

		var hasPermission = await UnitOfWork.ParticipantRepository.HasPermission(
			request.TripId,
			request.UserId,
			PermissionModule.Invitations.InviteOtherParticipants
		);

		if (hasPermission is false)
			return "No permission to invitation other participants";

		if (request.ExpiresAt < DateTime.UtcNow)
			return "Expiration must be in the future";


		var invitationLink = InvitationLink.Create(request.TripId, request.ExpiresAt, request.UserId);

		var generated = invitationLinkGenerator.Generate(invitationLink.Id);

		invitationLink.SetTokenHash(generated.TokenHash);

		using (var transaction = UnitOfWork.StartTransaction())
		{
			try
			{
				var lastActiveInvitationLink = await UnitOfWork.InvitationLinkRepository.FindActiveByTripIdAndUserId(
					request.TripId,
					request.UserId
				);

				if (lastActiveInvitationLink is not null)
				{
					lastActiveInvitationLink.Revoke();

					await UnitOfWork.InvitationLinkRepository.Update(lastActiveInvitationLink);
				}

				await UnitOfWork.InvitationLinkRepository.Insert(invitationLink);

				transaction.Commit();
			}
			catch (Exception ex)
			{
				transaction.Rollback();

				Logger.LogError(ex, "Failed to create invitation link. ({request})", request);

				throw;
			}
		}

		var result = new CreateInvitationLinkResult(
			invitationLink.Id,
			generated.InvitationLinkUrl,
			request.ExpiresAt
		);

		return Result<CreateInvitationLinkResult>.Success(result);
	}
}
