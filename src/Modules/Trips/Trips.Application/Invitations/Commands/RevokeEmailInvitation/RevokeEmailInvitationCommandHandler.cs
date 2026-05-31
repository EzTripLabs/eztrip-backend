using MediatR;
using Microsoft.Extensions.Logging;
using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;
using Trips.Domain.Repositories;

namespace Trips.Application.Invitations.Commands.RevokeEmailInvitation;

public sealed class RevokeEmailInvitationCommandHandler : CommandHandler<RevokeEmailInvitationCommand>
{
    public RevokeEmailInvitationCommandHandler(
        ILogger logger,
        IUnitOfWork unitOfWork,
        IMediator mediator)
        : base(logger, unitOfWork, mediator)
    {
    }

    public override async Task<Result> Handle(
        RevokeEmailInvitationCommand request,
        CancellationToken cancellationToken)
    {
        var invitation = await UnitOfWork.EmailInvitationRepository.FindById(request.InvitationId);

        if (invitation is null)
            return "Invitation not found";

        if (invitation.TripId != request.TripId)
            return "Invitation does not belong to this trip";

        if (!invitation.IsPending())
            return "Invitation is no longer pending";

        invitation.Revoke();

        await UnitOfWork.EmailInvitationRepository.Update(invitation);

        DomainEvents.AddRange(invitation.GetDomainEvents());

        await DispatchDomainEventsAsync(cancellationToken);

        return Result.Success();
    }
}
