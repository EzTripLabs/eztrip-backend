using System.Diagnostics;
using EzTrip.Api.Dtos.Expenses;
using EzTrip.Api.RealTime.Hubs.User;
using EzTrip.Api.RealTime.Hubs.User.Messages;
using EzTrip.Api.RealTime.Hubs.User.Messages.AccessRequest;
using EzTrip.Api.RealTime.Hubs.User.Messages.Event;
using EzTrip.Api.RealTime.Hubs.User.Messages.Expense;
using EzTrip.Api.RealTime.Hubs.User.Messages.Notification;
using EzTrip.Api.RealTime.Hubs.User.Messages.Budget;
using EzTrip.Api.RealTime.Hubs.User.Messages.PackingList;
using EzTrip.Api.RealTime.Hubs.User.Messages.Participant;
using EzTrip.Api.RealTime.Hubs.User.Messages.Permission;
using EzTrip.Api.RealTime.Hubs.User.Messages.Trip;
using EzTrip.Api.RealTime.Hubs.User.Messages.User;
using Microsoft.AspNetCore.SignalR;
using Trips.Domain.Aggregates.Trip;
using Trips.Domain.Aggregates.Trip.Event;
using Trips.Domain.Aggregates.Trip.Participant;
using Trips.Domain.Entities.User.Notification;
using Trips.Domain.Events.Trip;
using Trips.Domain.Events.Trip.Event;
using Trips.Domain.Events.Trip.Expense;
using Trips.Domain.Events.Trip.Invitation.AccessRequest;
using Trips.Domain.Events.Trip.Invitation.EmailInvitation;
using Trips.Domain.Events.Trip.PackingList;
using Trips.Domain.Events.User;
using Trips.Domain.Events.Trip.Participant;
using Trips.Domain.Events.User.Notification;
using Trips.Domain.Primitives;
using Trips.Domain.Repositories;
using Shared.Observability;

namespace EzTrip.Api.RealTime;

public class RealTimeEventsHandler :
	// Trip
	IDomainEventHandler<TripUpdatedDomainEvent>,
	IDomainEventHandler<TripDeletedDomainEvent>,

	// Notification
	IDomainEventHandler<NotificationCreatedDomainEvent>,

	// Participant
	IDomainEventHandler<ParticipantJoinedDomainEvent>,
	IDomainEventHandler<ParticipantRemovedDomainEvent>,
	IDomainEventHandler<ParticipantPermissionsUpdatedDomainEvent>,
	IDomainEventHandler<ParticipantAdminTransferredDomainEvent>,

	// AccessRequest
	IDomainEventHandler<AccessRequestedDomainEvent>,
	IDomainEventHandler<AccessRequestAcceptedDomainEvent>,
	IDomainEventHandler<AccessRequestRejectedDomainEvent>,

	// Event
	IDomainEventHandler<EventCreatedDomainEvent>,
	IDomainEventHandler<EventUpdatedDomainEvent>,
	IDomainEventHandler<EventDeletedDomainEvent>,

	// Expense
	IDomainEventHandler<ExpenseCreatedDomainEvent>,
	IDomainEventHandler<ExpenseUpdatedDomainEvent>,
	IDomainEventHandler<ExpenseDeletedDomainEvent>,

	// PackingList
	IDomainEventHandler<PackingListUpdatedDomainEvent>,

	// EmailInvitation
	IDomainEventHandler<EmailInvitationCreatedDomainEvent>,
	IDomainEventHandler<EmailInvitationRevokedDomainEvent>,
	IDomainEventHandler<EmailInvitationAcceptedDomainEvent>,

	// User
	IDomainEventHandler<AccountDeletedDomainEvent>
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

	#region Trip

	public async Task Handle(TripUpdatedDomainEvent domainEvent, CancellationToken cancellationToken)
	{
		await HandleWithTrace(domainEvent, "TripUpdated", async () =>
		{
			var trip = await unitOfWork.TripRepository.FindById(domainEvent.TripId);
			var participantsSummaries = await unitOfWork.ParticipantRepository.FindSummariesByTripsIds([domainEvent.TripId]);

			var tripSummary = new TripSummary(trip, participantsSummaries);
			var tripUpdatedMessage = new TripUpdatedMessage(tripSummary);

			await hubContext.Clients
				.Group(UserHub.TripGroup(domainEvent.TripId))
				.TripUpdated(tripUpdatedMessage);
		});
	}

	public async Task Handle(TripDeletedDomainEvent domainEvent, CancellationToken cancellationToken)
	{
		await HandleWithTrace(domainEvent, "TripDeleted", async () =>
		{
			var participantUserIds = await unitOfWork.ParticipantRepository.FindAllUsersIdsByTripId(domainEvent.TripId);

			var tripDeletedMessage = new TripDeletedMessage(
				domainEvent.TripId,
				domainEvent.TripName,
				domainEvent.DeletedByUserId
			);

			await hubContext.Clients
				.Group(UserHub.TripGroup(domainEvent.TripId))
				.TripDeleted(tripDeletedMessage);

			if (participantUserIds.Any())
			{
				await hubContext.Clients
					.Users(participantUserIds.Select(id => id.ToString()))
					.TripDeleted(tripDeletedMessage);
			}
		});
	}

	#endregion

	#region Notification

	public async Task Handle(NotificationCreatedDomainEvent domainEvent, CancellationToken cancellationToken)
	{
		await HandleWithTrace(domainEvent, "NotificationCreated", async () =>
		{
			var notificationDto = new NotificationDto(domainEvent.Notification);

			var notificationCreatedMessage = new NotificationCreatedMessage(
				notificationDto,
				domainEvent.Notification.TripId
			);

			await hubContext.Clients
				.User(domainEvent.Notification.UserId.ToString())
				.NotificationCreated(notificationCreatedMessage);
		});
	}

	#endregion


	#region Participant

	public async Task Handle(ParticipantJoinedDomainEvent domainEvent, CancellationToken cancellationToken)
	{
		await HandleWithTrace(domainEvent, "ParticipantJoined", async () =>
		{
			var participantSummary = await unitOfWork.ParticipantRepository.FindSummaryByTripIdAndUserId(domainEvent.TripId, domainEvent.UserId);

			var participantJoinedMessage = new ParticipantJoinedMessage(participantSummary);

			await hubContext.Clients
				.Group(UserHub.TripGroup(participantSummary.TripId))
				.ParticipantJoined(participantJoinedMessage);

			await hubContext.Clients
				.User(participantSummary.UserId.ToString())
				.ParticipantJoined(participantJoinedMessage);
		});
	}

	public async Task Handle(ParticipantRemovedDomainEvent domainEvent, CancellationToken cancellationToken)
	{
		await HandleWithTrace(domainEvent, "ParticipantRemoved", async () =>
		{
			var trip = await unitOfWork.TripRepository.FindById(domainEvent.TripId);

			var participantRemovedMessage = new ParticipantRemovedMessage(
				trip.Id,
				trip.Name,
				domainEvent.RemovedUserId,
				domainEvent.RemovedByUserId
			);

			await hubContext.Clients
				.Group(UserHub.TripGroup(domainEvent.TripId))
				.ParticipantRemoved(participantRemovedMessage);
		});
	}

	public async Task Handle(ParticipantPermissionsUpdatedDomainEvent domainEvent, CancellationToken cancellationToken)
	{
		await HandleWithTrace(domainEvent, "ParticipantPermissionsUpdated", async () =>
		{
			var permissionsUpdatedMessage = new PermissionsUpdatedMessage(
				domainEvent.TripId,
				domainEvent.UserId,
				domainEvent.Permissions
			);

			await hubContext.Clients
				.User(domainEvent.UserId.ToString())
				.PermissionsUpdated(permissionsUpdatedMessage);
		});
	}

	public async Task Handle(ParticipantAdminTransferredDomainEvent domainEvent, CancellationToken cancellationToken)
	{
		var adminTransferredMessage = new AdminTransferredMessage(
			domainEvent.TripId,
			domainEvent.PreviousAdminId,
			domainEvent.NewAdminId
		);

		await hubContext.Clients
			.User(domainEvent.NewAdminId.ToString())
			.AdminTransferred(adminTransferredMessage);
	}

	#endregion


	#region AccessRequest

	public async Task Handle(AccessRequestedDomainEvent domainEvent, CancellationToken cancellationToken)
	{
		await HandleWithTrace(domainEvent, "AccessRequested", async () =>
		{
			var accessRequestSummary = await unitOfWork.AccessRequestRepository.FindSummaryById(domainEvent.Id);

			var accessRequestedMessage = new AccessRequestedMessage(domainEvent.TripId, accessRequestSummary);

			await hubContext.Clients
				.Group(UserHub.TripGroup(domainEvent.TripId))
				.AccessRequested(accessRequestedMessage);
		});
	}

	public async Task Handle(AccessRequestAcceptedDomainEvent domainEvent, CancellationToken cancellationToken)
	{
		await HandleWithTrace(domainEvent, "AccessRequestAccepted", async () =>
		{
			var trip = await unitOfWork.TripRepository.FindById(domainEvent.TripId);

			var participantsSummaries = await unitOfWork.ParticipantRepository.FindSummariesByTripsIds([trip.Id]);

			var tripSummary = new TripSummary(trip, participantsSummaries);

			var accessRequestAcceptedMessage = new AccessRequestAcceptedMessage(
				domainEvent.Id,
				domainEvent.ReviewerId,
				domainEvent.RequesterId,
				tripSummary
			);

			await hubContext.Clients
				.Users([domainEvent.RequesterId.ToString(), domainEvent.ReviewerId.ToString()])
				.AccessRequestAccepted(accessRequestAcceptedMessage);
		});
	}

	public async Task Handle(AccessRequestRejectedDomainEvent domainEvent, CancellationToken cancellationToken)
	{
		await HandleWithTrace(domainEvent, "AccessRequestRejected", async () =>
		{
			var trip = await unitOfWork.TripRepository.FindById(domainEvent.TripId);

			var accessRequestRejectedMessage = new AccessRequestRejectedMessage(
				domainEvent.Id,
				domainEvent.ReviewerId,
				domainEvent.RequesterId,
				domainEvent.TripId,
				trip.Name
			);

			await hubContext.Clients
				.Group(UserHub.TripGroup(domainEvent.TripId))
				.AccessRequestRejected(accessRequestRejectedMessage);

			await hubContext.Clients
				.User(domainEvent.RequesterId.ToString())
				.AccessRequestRejected(accessRequestRejectedMessage);
		});
	}

	#endregion


	#region Event

	public async Task Handle(EventCreatedDomainEvent domainEvent, CancellationToken cancellationToken)
	{
		await HandleWithTrace(domainEvent, "EventCreated", async () =>
		{
			var eventSummary = await FindEventSummary(domainEvent.EventId);

			if (eventSummary is null)
				return;

			var message = new EventCreatedMessage(domainEvent.TripId, eventSummary);

			await hubContext.Clients
				.Group(UserHub.TripGroup(domainEvent.TripId))
				.EventCreated(message);
		});
	}

	public async Task Handle(EventUpdatedDomainEvent domainEvent, CancellationToken cancellationToken)
	{
		await HandleWithTrace(domainEvent, "EventUpdated", async () =>
		{
			var eventSummary = await FindEventSummary(domainEvent.EventId);

			if (eventSummary is null)
				return;

			var message = new EventUpdatedMessage(domainEvent.TripId, eventSummary);

			await hubContext.Clients
				.Group(UserHub.TripGroup(domainEvent.TripId))
				.EventUpdated(message);
		});
	}

	public async Task Handle(EventDeletedDomainEvent domainEvent, CancellationToken cancellationToken)
	{
		await HandleWithTrace(domainEvent, "EventDeleted", async () =>
		{
			var message = new EventDeletedMessage(domainEvent.EventId, domainEvent.TripId);

			await hubContext.Clients
				.Group(UserHub.TripGroup(domainEvent.TripId))
				.EventDeleted(message);
		});
	}

	#endregion


	#region Expense

	public async Task Handle(ExpenseCreatedDomainEvent domainEvent, CancellationToken cancellationToken)
	{
		await HandleWithTrace(domainEvent, "ExpenseCreated", async () =>
		{
			var expense = await unitOfWork.ExpenseRepository.FindById(domainEvent.ExpenseId);

			if (expense is null)
				return;

			var message = new ExpenseCreatedMessage(domainEvent.TripId, ExpenseDto.FromEntity(expense));

			if (expense.IsPrivate)
			{
				await hubContext.Clients
					.Users(expense.GetInvolvedUserIds().Select(id => id.ToString()))
					.ExpenseCreated(message);

				await NotifyBudgetUpdatesAsync(domainEvent.TripId, expense.GetInvolvedUserIds());

				return;
			}

			await hubContext.Clients
				.Group(UserHub.TripGroup(domainEvent.TripId))
				.ExpenseCreated(message);

			await NotifyBudgetUpdatesAsync(domainEvent.TripId, expense.GetInvolvedUserIds());
		});
	}

	public async Task Handle(ExpenseUpdatedDomainEvent domainEvent, CancellationToken cancellationToken)
	{
		await HandleWithTrace(domainEvent, "ExpenseUpdated", async () =>
		{
			var expense = await unitOfWork.ExpenseRepository.FindById(domainEvent.ExpenseId);

			if (expense is null)
				return;

			var message = new ExpenseUpdatedMessage(domainEvent.TripId, ExpenseDto.FromEntity(expense));

			if (expense.IsPrivate)
			{
				await hubContext.Clients
					.Users(expense.GetInvolvedUserIds().Select(id => id.ToString()))
					.ExpenseUpdated(message);

				await NotifyBudgetUpdatesAsync(domainEvent.TripId, expense.GetInvolvedUserIds());

				return;
			}

			await hubContext.Clients
				.Group(UserHub.TripGroup(domainEvent.TripId))
				.ExpenseUpdated(message);

			await NotifyBudgetUpdatesAsync(domainEvent.TripId, expense.GetInvolvedUserIds());
		});
	}

	public async Task Handle(ExpenseDeletedDomainEvent domainEvent, CancellationToken cancellationToken)
	{
		await HandleWithTrace(domainEvent, "ExpenseDeleted", async () =>
		{
			var message = new ExpenseDeletedMessage(domainEvent.ExpenseId, domainEvent.TripId);

			await hubContext.Clients
				.Group(UserHub.TripGroup(domainEvent.TripId))
				.ExpenseDeleted(message);

			await NotifyBudgetUpdatesAsync(domainEvent.TripId, domainEvent.InvolvedUserIds);
		});
	}

	#endregion


	#region PackingList

	public async Task Handle(PackingListUpdatedDomainEvent domainEvent, CancellationToken cancellationToken)
	{
		await HandleWithTrace(domainEvent, "PackingListUpdated", async () =>
		{
			var packingList = await unitOfWork.PackingListRepository.FindSummary(
				domainEvent.TripId,
				domainEvent.UserId
			);

			if (packingList is null)
				return;

			var message = new PackingListUpdatedMessage(
				domainEvent.TripId,
				domainEvent.UserId,
				packingList
			);

			await hubContext.Clients
				.User(domainEvent.UserId.ToString())
				.PackingListUpdated(message);
		});
	}

	#endregion


	#region EmailInvitation

	public async Task Handle(EmailInvitationCreatedDomainEvent domainEvent, CancellationToken cancellationToken)
	{
		await HandleWithTrace(domainEvent, "EmailInvitationCreated", async () =>
		{
			var message = new EmailInvitationCreatedMessage(
				domainEvent.InvitationId,
				domainEvent.TripId,
				domainEvent.Email,
				domainEvent.ExpiresAt
			);

			await hubContext.Clients
				.Group(UserHub.TripGroup(domainEvent.TripId))
				.EmailInvitationCreated(message);
		});
	}

	public async Task Handle(EmailInvitationRevokedDomainEvent domainEvent, CancellationToken cancellationToken)
	{
		await HandleWithTrace(domainEvent, "EmailInvitationRevoked", async () =>
		{
			var message = new EmailInvitationRevokedMessage(
				domainEvent.InvitationId,
				domainEvent.TripId,
				domainEvent.Email
			);

			await hubContext.Clients
				.Group(UserHub.TripGroup(domainEvent.TripId))
				.EmailInvitationRevoked(message);
		});
	}

	public async Task Handle(EmailInvitationAcceptedDomainEvent domainEvent, CancellationToken cancellationToken)
	{
		await HandleWithTrace(domainEvent, "EmailInvitationAccepted", async () =>
		{
			var message = new EmailInvitationAcceptedMessage(
				domainEvent.InvitationId,
				domainEvent.TripId,
				domainEvent.Email
			);

			await hubContext.Clients
				.Group(UserHub.TripGroup(domainEvent.TripId))
				.EmailInvitationAccepted(message);
		});
	}

	#endregion


	#region User

	public async Task Handle(AccountDeletedDomainEvent domainEvent, CancellationToken cancellationToken)
	{
		var forceLogoutMessage = new ForceLogoutMessage(domainEvent.UserId);

		await hubContext.Clients
			.User(domainEvent.UserId.ToString())
			.ForceLogout(forceLogoutMessage);
	}

	#endregion


	private async Task<EventSummary?> FindEventSummary(Guid eventId)
	{
		var tripEvent = await unitOfWork.EventRepository.FindById(eventId);

		if (tripEvent is null)
			return null;

		var participantsIds = await unitOfWork.EventParticipantRepository.FindUserIdsByEventId(eventId);

		return new EventSummary(tripEvent, participantsIds);
	}

	private async Task NotifyBudgetUpdatesAsync(Guid tripId, IEnumerable<Guid> userIds)
	{
		foreach (var userId in userIds)
		{
			var participant = await unitOfWork.ParticipantRepository.FindByTripIdAndUserId(tripId, userId);

			if (participant?.Budget is not decimal amount || participant.BudgetCurrency is not string currency)
				continue;

			var used = await unitOfWork.ExpenseRepository.SumOwedAmountByUser(tripId, userId, currency);

			var budgetSummary = ParticipantBudgetSummary.Create(amount, currency, used);

			var message = new ParticipantBudgetUpdatedMessage(tripId, budgetSummary);

			await hubContext.Clients
				.User(userId.ToString())
				.BudgetUpdated(message);
		}
	}

	private static async Task HandleWithTrace<T>(T _domainEvent, string eventName, Func<Task> handler)
	{
		using var activity = TelemetryActivitySources.Application.StartActivity(
			$"SignalR: {eventName}", ActivityKind.Internal);

		if (activity is not null)
		{
			activity.SetTag(TelemetryTags.SignalrEvent, eventName);
			activity.SetTag(TelemetryTags.SignalrEventType, typeof(T).FullName);
		}

		try
		{
			await handler();
		}
		catch
		{
			activity?.SetStatus(ActivityStatusCode.Error);
			throw;
		}
	}
}
