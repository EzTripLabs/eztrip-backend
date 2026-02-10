using MediatR;
using Microsoft.Extensions.Logging;
using Trips.Application.Abstractions;
using Trips.Domain.Entities.User.Notification;
using Trips.Domain.Events.Trip.Invitation.AccessRequest;
using Trips.Domain.Primitives;
using Trips.Domain.Repositories;
using Trips.Domain.Translation;
using Trips.Domain.ValueObjects;

namespace Trips.Application.DomainEventsHandlers;

public class NotificationEventsHandler : DomainEventsHandler,
	IDomainEventHandler<AccessRequestedDomainEvent>,
	IDomainEventHandler<AccessRequestAcceptedDomainEvent>,
	IDomainEventHandler<AccessRequestRejectedDomainEvent>
{
	public NotificationEventsHandler(ILogger logger, IUnitOfWork unitOfWork, IMediator mediator)
		: base(logger, unitOfWork, mediator) { }

	public async Task Handle(AccessRequestedDomainEvent domainEvent, CancellationToken cancellationToken)
	{
		var requester = await UnitOfWork.UserRepository.FindById(domainEvent.RequesterId);

		if (requester is null)
			return;

		var usersIdsToNotify = await UnitOfWork.ParticipantRepository.FindUsersIdsByTripIdAndPermission(
			domainEvent.TripId,
			PermissionModule.Invitations.AcceptInvitations
		);

		List<Notification> notificationsToSave = [];

		usersIdsToNotify = usersIdsToNotify.Except([requester.Id]);

		if (!usersIdsToNotify.Any())
			return;

		foreach (var userId in usersIdsToNotify)
		{
			var notification = Notification.Create(
				domainEvent.TripId,
				userId,
				NotificationType.TripAccessRequest,
				referenceId: domainEvent.Id,
				payload: new(
					Title: TranslationKeys.Notifications.TripAccessRequest.Title,
					Description: TranslationKeys.Notifications.TripAccessRequest.Description,
					Parameters: new() { ["requesterName"] = requester.Name },
					Visual: new(
						Actors: [
							new(
								Id: requester.Id,
								DisplayName: requester.Name,
								Type: NotificationActorType.User,
								Visual: new (
									NotificationVisualType.AvatarUrl,
									Value: requester.AvatarUrl
								)
							)
						]
					)
				)
			);

			DomainEvents.AddRange(notification.GetDomainEvents());

			notificationsToSave.Add(notification);
		}

		await UnitOfWork.NotificationRepository.BulkInsert(notificationsToSave);

		await DispatchDomainEventsAsync(cancellationToken);
	}

	public async Task Handle(AccessRequestAcceptedDomainEvent notification, CancellationToken cancellationToken)
	{
		await UnitOfWork.NotificationRepository.ResolveByReference(
			NotificationType.TripAccessRequest,
			notification.Id
		);
	}

	public async Task Handle(AccessRequestRejectedDomainEvent notification, CancellationToken cancellationToken)
	{
		await UnitOfWork.NotificationRepository.ResolveByReference(
			NotificationType.TripAccessRequest,
			notification.Id
		);
	}
}
