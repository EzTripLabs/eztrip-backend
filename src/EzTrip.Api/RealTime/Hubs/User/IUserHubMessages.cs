using EzTrip.Api.RealTime.Hubs.User.Messages;
using EzTrip.Api.RealTime.Hubs.User.Messages.AccessRequest;
using EzTrip.Api.RealTime.Hubs.User.Messages.Event;
using EzTrip.Api.RealTime.Hubs.User.Messages.Expense;
using EzTrip.Api.RealTime.Hubs.User.Messages.Notification;
using EzTrip.Api.RealTime.Hubs.User.Messages.PackingList;
using EzTrip.Api.RealTime.Hubs.User.Messages.Participant;
using EzTrip.Api.RealTime.Hubs.User.Messages.Permission;
using EzTrip.Api.RealTime.Hubs.User.Messages.Budget;
using EzTrip.Api.RealTime.Hubs.User.Messages.Trip;
using EzTrip.Api.RealTime.Hubs.User.Messages.User;

namespace EzTrip.Api.RealTime.Hubs.User;

public interface IUserHubMessages
{
	#region Trip
	public Task TripUpdated(TripUpdatedMessage message);
	public Task TripDeleted(TripDeletedMessage message);
	#endregion

	#region Notification
	public Task NotificationCreated(NotificationCreatedMessage message);
	#endregion

	#region Participant
	public Task ParticipantJoined(ParticipantJoinedMessage message);
	public Task ParticipantRemoved(ParticipantRemovedMessage message);
	public Task AdminTransferred(AdminTransferredMessage message);
	#endregion

	#region Permission
	public Task PermissionsUpdated(PermissionsUpdatedMessage message);
	#endregion

	#region AccessRequest
	public Task AccessRequested(AccessRequestedMessage message);
	public Task AccessRequestAccepted(AccessRequestAcceptedMessage message);
	public Task AccessRequestRejected(AccessRequestRejectedMessage message);
	#endregion

	#region Event
	public Task EventCreated(EventCreatedMessage message);
	public Task EventUpdated(EventUpdatedMessage message);
	public Task EventDeleted(EventDeletedMessage message);
	#endregion

	#region Expense
	public Task ExpenseCreated(ExpenseCreatedMessage message);
	public Task ExpenseUpdated(ExpenseUpdatedMessage message);
	public Task ExpenseDeleted(ExpenseDeletedMessage message);
	#endregion

	#region Budget
	public Task BudgetUpdated(ParticipantBudgetUpdatedMessage message);
	#endregion

	#region PackingList
	public Task PackingListUpdated(PackingListUpdatedMessage message);
	#endregion

	#region EmailInvitation
	public Task EmailInvitationCreated(EmailInvitationCreatedMessage message);
	public Task EmailInvitationRevoked(EmailInvitationRevokedMessage message);
	public Task EmailInvitationAccepted(EmailInvitationAcceptedMessage message);
	#endregion

	#region User
	public Task ForceLogout(ForceLogoutMessage message);
	#endregion
}
