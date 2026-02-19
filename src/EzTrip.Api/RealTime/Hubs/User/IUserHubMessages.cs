using EzTrip.Api.RealTime.Hubs.User.Messages.Notification;
using EzTrip.Api.RealTime.Hubs.User.Messages.Participant;

namespace EzTrip.Api.RealTime.Hubs.User;

internal interface IUserHubMessages
{
	#region Notification
	public Task NotificationCreated(NotificationCreatedMessage message);
	#endregion

	#region Participant
	public Task ParticipantJoined(ParticipantJoinedMessage message);
	public Task ParticipantRemoved(ParticipantRemovedMessage message);
	#endregion
}
