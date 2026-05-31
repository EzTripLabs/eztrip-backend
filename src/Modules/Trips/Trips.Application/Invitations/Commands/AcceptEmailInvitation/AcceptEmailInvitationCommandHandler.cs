using MediatR;
using Microsoft.Extensions.Logging;
using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;
using Trips.Domain.Repositories;
using Trips.Domain.Services.Trip.Invitations;
using Trips.Domain.Services.Trip.Participants;

namespace Trips.Application.Invitations.Commands.AcceptEmailInvitation;

public sealed class AcceptEmailInvitationCommandHandler : CommandHandler<AcceptEmailInvitationCommand, Guid>
{
	public AcceptEmailInvitationCommandHandler(
		ILogger logger,
		IUnitOfWork unitOfWork,
		IMediator mediator
	) : base(logger, unitOfWork, mediator) { }

	public override async Task<Result<Guid>> Handle(
		AcceptEmailInvitationCommand request,
		CancellationToken cancellationToken
	)
	{
		var tokenHash = InvitationGenerator.Hash(request.Token);

		var invitation = await UnitOfWork.EmailInvitationRepository.FindByTokenHash(tokenHash);

		if (invitation is null)
			return "Invitation not found or invalid.";

		if (!invitation.IsPending())
			return "This invitation has expired or has already been accepted.";

		var user = await UnitOfWork.UserRepository.FindById(request.UserId);

		if (user is null)
			return "User not found.";

		var account = await UnitOfWork.AccountRepository.FindByUserId(user.Id);

		if (account is null || !string.Equals(account.Email, invitation.Email, StringComparison.OrdinalIgnoreCase))
			return "This invitation was sent to a different email address.";

		invitation.Accept();

		using (var transaction = UnitOfWork.StartTransaction())
		{
			try
			{
				var unitOfWorkTx = UnitOfWork.WithTransaction(transaction);

				await unitOfWorkTx.EmailInvitationRepository.Update(invitation);

				var participantsManager = new ParticipantsManager(Logger, unitOfWorkTx);

				await participantsManager.AddParticipant(invitation.TripId, user.Id);

				DomainEvents.AddRange(invitation.GetDomainEvents());
				DomainEvents.AddRange(participantsManager.GetDomainEvents());

				transaction.Commit();
			}
			catch (Exception ex)
			{
				transaction.Rollback();

				Logger.LogError(
					ex,
					"Failed to accept email invitation. Trip: {TripId}, User: {UserId}",
					invitation.TripId, request.UserId
				);

				throw;
			}
		}

		await DispatchDomainEventsAsync(cancellationToken);

		Logger.LogInformation(
			"User {UserId} accepted email invitation and joined trip {TripId}",
			request.UserId, invitation.TripId
		);

		return Result<Guid>.Success(invitation.TripId);
	}
}
