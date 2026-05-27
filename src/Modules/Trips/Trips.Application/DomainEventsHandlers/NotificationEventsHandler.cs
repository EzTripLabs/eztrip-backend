using MediatR;
using Microsoft.Extensions.Logging;
using Trips.Application.Abstractions;
using Trips.Domain.Entities.User.Notification;
using Trips.Domain.Events.Trip.Invitation.AccessRequest;
using Trips.Domain.Events.Trip.Participant;
using Trips.Domain.Primitives;
using Trips.Domain.Repositories;
using Trips.Domain.Translation;
using Trips.Domain.ValueObjects;


namespace Trips.Application.DomainEventsHandlers;

public class NotificationEventsHandler : DomainEventsHandler,
	IDomainEventHandler<AccessRequestedDomainEvent>,
	IDomainEventHandler<AccessRequestAcceptedDomainEvent>,
	IDomainEventHandler<AccessRequestRejectedDomainEvent>,

	IDomainEventHandler<ParticipantJoinedDomainEvent>,
	IDomainEventHandler<ParticipantRemovedDomainEvent>,
	IDomainEventHandler<ParticipantAdminTransferredDomainEvent>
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

	public async Task Handle(AccessRequestAcceptedDomainEvent domainEvent, CancellationToken cancellationToken)
	{
		await UnitOfWork.NotificationRepository.ResolveByReference(
			NotificationType.TripAccessRequest,
			domainEvent.Id
		);
	}

	public async Task Handle(AccessRequestRejectedDomainEvent domainEvent, CancellationToken cancellationToken)
	{
		await UnitOfWork.NotificationRepository.ResolveByReference(
			NotificationType.TripAccessRequest,
			domainEvent.Id
		);
	}

	public async Task Handle(ParticipantJoinedDomainEvent domainEvent, CancellationToken cancellationToken)
	{
		var newParticipant = await UnitOfWork.UserRepository.FindById(domainEvent.UserId);

		if (newParticipant is null)
			return;

		var usersIdsToNotify = await UnitOfWork.ParticipantRepository.FindAllUsersIdsByTripId(
			domainEvent.TripId
		);

		List<Notification> notificationsToSave = [];

		usersIdsToNotify = usersIdsToNotify.Except([newParticipant.Id]);

		if (!usersIdsToNotify.Any())
			return;

		foreach (var userId in usersIdsToNotify)
		{
			var notification = Notification.Create(
				domainEvent.TripId,
				userId,
				NotificationType.ParticipantJoined,
				referenceId: domainEvent.UserId,
				payload: new(
					Title: TranslationKeys.Notifications.ParticipantJoined.Title,
					Description: TranslationKeys.Notifications.ParticipantJoined.Description,
					Parameters: new() { ["participantName"] = newParticipant.Name },
					Visual: new(
						Actors: [
							new(
								Id: newParticipant.Id,
								DisplayName: newParticipant.Name,
								Type: NotificationActorType.User,
								Visual: new (
									NotificationVisualType.AvatarUrl,
									Value: newParticipant.AvatarUrl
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

	public async Task Handle(ParticipantRemovedDomainEvent domainEvent, CancellationToken cancellationToken)
	{
		var removedParticipant = await UnitOfWork.UserRepository.FindById(domainEvent.RemovedUserId);

		var removedBy = await UnitOfWork.UserRepository.FindById(domainEvent.RemovedByUserId);

		if (removedParticipant is null || removedBy is null)
			return;

		var usersIdsToNotify = await UnitOfWork.ParticipantRepository.FindAllUsersIdsByTripId(
			domainEvent.TripId
		);

		usersIdsToNotify = usersIdsToNotify.Except([
			removedParticipant.Id,
			removedBy.Id
		]);

		if (!usersIdsToNotify.Any())
			return;

		List<Notification> notificationsToSave = [];

		foreach (var userId in usersIdsToNotify)
		{
			var notification = Notification.Create(
				domainEvent.TripId,
				userId,
				NotificationType.ParticipantRemoved,
				referenceId: domainEvent.RemovedUserId,
				payload: new(
					Title: TranslationKeys.Notifications.ParticipantRemoved.Title,
					Description: TranslationKeys.Notifications.ParticipantRemoved.Description,
					Parameters: new()
					{
						["removedByName"] = removedBy.Name,
						["removedParticipantName"] = removedParticipant.Name
					},
					Visual: new(
						Actors: [
							new(
								Id: removedBy.Id,
								DisplayName: removedBy.Name,
								Type: NotificationActorType.User,
								Visual: new(
									NotificationVisualType.AvatarUrl,
									Value: removedBy.AvatarUrl
								)
							),
							new(
								Id: removedParticipant.Id,
								DisplayName: removedParticipant.Name,
								Type: NotificationActorType.User,
								Visual: new(
									NotificationVisualType.AvatarUrl,
									Value: removedParticipant.AvatarUrl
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

	public async Task Handle(ParticipantAdminTransferredDomainEvent domainEvent, CancellationToken cancellationToken)
	{
		var previousAdmin = await UnitOfWork.UserRepository.FindById(domainEvent.PreviousAdminId);
		var newAdmin = await UnitOfWork.UserRepository.FindById(domainEvent.NewAdminId);

		if (previousAdmin is null || newAdmin is null)
			return;

		var usersIdsToNotify = await UnitOfWork.ParticipantRepository.FindAllUsersIdsByTripId(
			domainEvent.TripId
		);

		usersIdsToNotify = usersIdsToNotify.Except([domainEvent.NewAdminId]);

		List<Notification> notificationsToSave = [];

		foreach (var userId in usersIdsToNotify)
		{
			var notification = Notification.Create(
				domainEvent.TripId,
				userId,
				NotificationType.ParticipantAdminTransferred,
				referenceId: domainEvent.NewAdminId,
				payload: new(
					Title: TranslationKeys.Notifications.ParticipantAdminTransferred.Title,
					Description: TranslationKeys.Notifications.ParticipantAdminTransferred.Description,
					Parameters: new()
					{
						["previousAdminName"] = previousAdmin.Name,
						["newAdminName"] = newAdmin.Name
					},
					Visual: new(
						Actors: [
							new(
								Id: previousAdmin.Id,
								DisplayName: previousAdmin.Name,
								Type: NotificationActorType.User,
								Visual: new(
									NotificationVisualType.AvatarUrl,
									Value: previousAdmin.AvatarUrl
								)
							),
							new(
								Id: newAdmin.Id,
								DisplayName: newAdmin.Name,
								Type: NotificationActorType.User,
								Visual: new(
									NotificationVisualType.AvatarUrl,
									Value: newAdmin.AvatarUrl
								)
							)
						]
					)
				)
			);

			DomainEvents.AddRange(notification.GetDomainEvents());
			notificationsToSave.Add(notification);
		}

		var newAdminNotification = Notification.Create(
			domainEvent.TripId,
			domainEvent.NewAdminId,
			NotificationType.YouAreNewAdmin,
			referenceId: domainEvent.NewAdminId,
			payload: new(
				Title: TranslationKeys.Notifications.YouAreNewAdmin.Title,
				Description: TranslationKeys.Notifications.YouAreNewAdmin.Description,
				Parameters: new()
				{
					["previousAdminName"] = previousAdmin.Name
				},
				Visual: new(
					Actors: [
						new(
							Id: previousAdmin.Id,
							DisplayName: previousAdmin.Name,
							Type: NotificationActorType.User,
							Visual: new(
								NotificationVisualType.AvatarUrl,
								Value: previousAdmin.AvatarUrl
							)
						)
					]
				)
			)
		);

		DomainEvents.AddRange(newAdminNotification.GetDomainEvents());
		notificationsToSave.Add(newAdminNotification);

		await UnitOfWork.NotificationRepository.BulkInsert(notificationsToSave);

		await DispatchDomainEventsAsync(cancellationToken);
	}
}
