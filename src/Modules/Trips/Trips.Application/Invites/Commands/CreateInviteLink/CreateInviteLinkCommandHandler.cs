using MediatR;
using Microsoft.Extensions.Logging;
using Trips.Application.Abstractions;
using Trips.Domain.Entities.Trip.Invites;
using Trips.Domain.Repositories;
using Trips.Domain.Services.Trip.Invites;
using Trips.Domain.ValueObjects;

namespace Trips.Application.Invites.Commands.CreateInviteLink;

public class CreateInviteLinkCommandHandler : CommandHandler<CreateInviteLinkCommand, CreateInviteLinkResult>
{
	private readonly InviteLinkGenerator inviteLinkGenerator;

	public CreateInviteLinkCommandHandler(
		ILogger logger,
		IUnitOfWork unitOfWork,
		IMediator mediator,
		InviteLinkGenerator inviteLinkGenerator
	)
		: base(logger, unitOfWork, mediator)
	{
		this.inviteLinkGenerator = inviteLinkGenerator;
	}

	public override async Task<Result<CreateInviteLinkResult>> Handle(CreateInviteLinkCommand request, CancellationToken cancellationToken)
	{
		var trip = await UnitOfWork.TripRepository.FindById(request.TripId);

		if (trip is null)
			return "Trip not found";

		var hasPermission = await UnitOfWork.ParticipantRepository.HasPermission(
			request.TripId,
			request.UserId,
			PermissionModule.Invites.InviteOtherParticipants
		);

		if (hasPermission is false)
			return "No permission to invite other participants";

		if (request.ExpiresAt < DateTime.UtcNow)
			return "Expiration must be in the future";


		var inviteLink = InviteLink.Create(request.TripId, request.ExpiresAt, request.UserId);

		var generated = inviteLinkGenerator.Generate(inviteLink.Id);

		inviteLink.SetTokenHash(generated.TokenHash);

		using (var transaction = UnitOfWork.StartTransaction())
		{
			try
			{
				var lastActiveInviteLink = await UnitOfWork.InviteLinkRepository.FindActiveByTripIdAndUserId(
					request.TripId,
					request.UserId
				);

				if (lastActiveInviteLink is not null)
				{
					lastActiveInviteLink.Revoke();

					await UnitOfWork.InviteLinkRepository.Update(lastActiveInviteLink);
				}

				await UnitOfWork.InviteLinkRepository.Insert(inviteLink);

				transaction.Commit();
			}
			catch (Exception ex)
			{
				transaction.Rollback();

				Logger.LogError(ex, "Failed to create invite link. ({request})", request);

				throw;
			}
		}

		var result = new CreateInviteLinkResult(
			inviteLink.Id,
			generated.InviteLinkUrl,
			request.ExpiresAt
		);

		return Result<CreateInviteLinkResult>.Success(result);
	}
}
