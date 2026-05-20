using MediatR;
using Microsoft.Extensions.Logging;
using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;
using Trips.Domain.Entities.Trip.Invitation;
using Trips.Domain.Repositories;
using Trips.Domain.Services.Trip.Invitations;
using Trips.Domain.ValueObjects;

namespace Trips.Application.Invitations.Commands.CreateInvitationLink;

public class CreateInvitationLinkCommandHandler : CommandHandler<CreateInvitationLinkCommand, CreateInvitationLinkResult>
{
	private readonly InvitationGenerator invitationLinkGenerator;

	public CreateInvitationLinkCommandHandler(
		ILogger logger,
		IUnitOfWork unitOfWork,
		IMediator mediator,
		InvitationGenerator invitationLinkGenerator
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

		if (request.ExpiresAt < DateTime.UtcNow)
			return "Expiration must be in the future";

		var invitationLink = InvitationLink.Create(request.TripId, request.ExpiresAt, request.UserId);

		var generated = invitationLinkGenerator.Generate(invitationLink.Id, InvitationGeneratorStrategy.ForInvitationLink);

		invitationLink.SetTokenHash(generated.TokenHash);

		using (var transaction = UnitOfWork.StartTransaction())
		{
			try
			{
				var unitOfWorkTx = UnitOfWork.WithTransaction(transaction);

				var lastActiveInvitationLink = await unitOfWorkTx.InvitationLinkRepository.FindActiveByTripIdAndUserId(
					request.TripId,
					request.UserId
				);

				if (lastActiveInvitationLink is not null)
				{
					lastActiveInvitationLink.Revoke();

					await unitOfWorkTx.InvitationLinkRepository.Update(lastActiveInvitationLink);
				}

				await unitOfWorkTx.InvitationLinkRepository.Insert(invitationLink);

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
			generated.InvitationUrl,
			request.ExpiresAt
		);

		return Result<CreateInvitationLinkResult>.Success(result);
	}
}
