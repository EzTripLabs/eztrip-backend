using MediatR;
using Microsoft.Extensions.Logging;
using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;
using Trips.Domain.Entities.Trip.Permissions;
using Trips.Domain.Events.Trip.Participant;
using Trips.Domain.Repositories;
using Trips.Domain.ValueObjects;

namespace Trips.Application.Participants.Commands.UpdatePermissions;

public sealed class UpdatePermissionsCommandHandler : CommandHandler<UpdatePermissionsCommand>
{
	public UpdatePermissionsCommandHandler(
		ILogger<UpdatePermissionsCommandHandler> logger,
		IUnitOfWork unitOfWork,
		IMediator mediator
	) : base(logger, unitOfWork, mediator) { }

	public async override Task<Result> Handle(UpdatePermissionsCommand request, CancellationToken cancellationToken)
	{
		var participant = await UnitOfWork.ParticipantRepository.FindByTripIdAndUserId(
			request.TripId,
			request.UserId
		);

		if (participant is null or { Active: false })
			return "Participant not found.";

		if (participant.IsAdmin)
			return "Admin permissions are managed automatically.";

		var permissions = request.Permissions.FillWithDefaults();

		await UnitOfWork.ParticipantRepository.UpsertPermissions(
			ParticipantPermissions.Create(
				request.TripId,
				request.UserId,
				permissions
			)
		);

		DomainEvents.Add(new ParticipantPermissionsUpdatedDomainEvent(
			request.TripId,
			request.UserId,
			permissions
		));

		await DispatchDomainEventsAsync(cancellationToken);

		return Result.Success();
	}
}
