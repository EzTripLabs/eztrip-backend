using MediatR;
using Microsoft.Extensions.Logging;
using Trips.Application.Abstractions;
using Trips.Domain.Entities.User.Notification;
using Trips.Domain.Events.Trip.Invitation.AccessRequest;
using Trips.Domain.Repositories;
using Trips.Domain.Translation;
using Trips.Domain.ValueObjects;

namespace Trips.Application.DomainEventsHandlers;

public class NotificationEventsHandler :
	DomainEventsHandler<AccessRequestedDomainEvent>
{
	public NotificationEventsHandler(ILogger logger, IUnitOfWork unitOfWork, IMediator mediator)
		: base(logger, unitOfWork, mediator) { }

	public async override Task Handle(AccessRequestedDomainEvent domainEvent, CancellationToken cancellationToken)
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
				payload: new
				{
					tripId = domainEvent.TripId,
					requesterId = requester.Id,
					requesterName = requester.Name,
					title = TranslationKeys.Notifications.TripAccessRequest.Title,
					description = TranslationKeys.Notifications.TripAccessRequest.Description,
				}
			);

			DomainEvents.AddRange(notification.GetDomainEvents());

			notificationsToSave.Add(notification);
		}

		await UnitOfWork.NotificationRepository.BulkInsert(notificationsToSave);

		await DispatchDomainEventsAsync(cancellationToken);
	}
}
