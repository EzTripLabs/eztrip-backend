using EzTrip.Api.RealTime.Hubs.User;
using EzTrip.Api.RealTime.Hubs.User.Messages.Notification;
using EzTrip.Api.RealTime.Hubs.User.Messages.Participant;
using Microsoft.AspNetCore.SignalR;
using Trips.Domain.Entities.User.Notification;
using Trips.Domain.Events.Trip.Participant;
using Trips.Domain.Events.User.Notification;
using Trips.Domain.Primitives;
using Trips.Domain.Repositories;

namespace EzTrip.Api.RealTime;

internal class RealTimeEventsHandler :
	// Notification
	IDomainEventHandler<NotificationCreatedDomainEvent>,

	// Participant
	IDomainEventHandler<ParticipantJoinedDomainEvent>,
	IDomainEventHandler<ParticipantRemovedDomainEvent>
{
	private readonly ILogger logger;
	private readonly IUnitOfWork unitOfWork;
	private readonly IHubContext<UserHub, IUserHubMessages> hubContext;

	public RealTimeEventsHandler(
		ILogger logger,
		IUnitOfWork unitOfWork,
		IHubContext<UserHub, IUserHubMessages> hubContext
	)
	{
		this.logger = logger;
		this.unitOfWork = unitOfWork;
		this.hubContext = hubContext;
	}

	#region Notification

	public async Task Handle(NotificationCreatedDomainEvent domainEvent, CancellationToken cancellationToken)
	{
		var notificationDto = new NotificationDto(domainEvent.Notification);

		var notificationCreatedMessage = new NotificationCreatedMessage(notificationDto);

		await hubContext.Clients
			.User(domainEvent.Notification.UserId.ToString())
			.NotificationCreated(notificationCreatedMessage);
	}

	#endregion


	#region Participant

	public async Task Handle(ParticipantJoinedDomainEvent domainEvent, CancellationToken cancellationToken)
	{
		var participantSummary = await unitOfWork.ParticipantRepository.FindSummaryByTripIdAndUserId(domainEvent.TripId, domainEvent.UserId);

		var participantJoinedMessage = new ParticipantJoinedMessage(participantSummary);

		await hubContext.Clients
			.Group(UserHub.TripGroup(participantSummary.TripId))
			.ParticipantJoined(participantJoinedMessage);
	}

	public async Task Handle(ParticipantRemovedDomainEvent domainEvent, CancellationToken cancellationToken)
	{
		var participantSummary = await unitOfWork.ParticipantRepository.FindSummaryByTripIdAndUserId(domainEvent.TripId, domainEvent.RemovedUserId);

		var participantRemovedMessage = new ParticipantRemovedMessage(participantSummary);

		await hubContext.Clients
			.Group(UserHub.TripGroup(participantSummary.TripId))
			.ParticipantRemoved(participantRemovedMessage);
	}

	#endregion
}
