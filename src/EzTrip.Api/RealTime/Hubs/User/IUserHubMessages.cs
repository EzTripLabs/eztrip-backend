using EzTrip.Api.RealTime.Hubs.User.Messages.AccessRequest;
using EzTrip.Api.RealTime.Hubs.User.Messages.Expense;
using EzTrip.Api.RealTime.Hubs.User.Messages.Notification;
using EzTrip.Api.RealTime.Hubs.User.Messages.Participant;
using EzTrip.Api.RealTime.Hubs.User.Messages.Permission;
using EzTrip.Api.RealTime.Hubs.User.Messages.Trip;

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
	#endregion

	#region Permission
	public Task PermissionsUpdated(PermissionsUpdatedMessage message);
	#endregion

	#region AccessRequest
	public Task AccessRequested(AccessRequestedMessage message);
	public Task AccessRequestAccepted(AccessRequestAcceptedMessage message);
	public Task AccessRequestRejected(AccessRequestRejectedMessage message);
	#endregion

	#region Expense
	public Task ExpenseCreated(ExpenseCreatedMessage message);
	public Task ExpenseUpdated(ExpenseUpdatedMessage message);
	public Task ExpenseDeleted(ExpenseDeletedMessage message);
	#endregion
}
