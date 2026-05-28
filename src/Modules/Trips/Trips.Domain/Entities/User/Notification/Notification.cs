using Newtonsoft.Json;
using Trips.Domain.Events.User.Notification;
using Trips.Domain.Primitives;

namespace Trips.Domain.Entities.User.Notification;

public enum NotificationType
{
	TripAccessRequest = 1,
	ParticipantJoined = 2,
	ParticipantRemoved = 3,
	ParticipantAdminTransferred = 4,
	YouAreNewAdmin = 5,
}

public enum NotificationStatus
{
	Unread = 1,
	Read = 2,
	Resolved = 3,
}

public class Notification : Entity
{
	public Guid Id { get; private set; }
	public Guid? TripId { get; private set; }
	public Guid UserId { get; private set; }
	public NotificationType Type { get; private set; }
	public Guid ReferenceId { get; private set; }
	public NotificationStatus Status { get; private set; }
	public string PayloadJson { get; private set; }
	public DateTime CreatedAt { get; private set; }
	public DateTime? StatusChangedAt { get; private set; }

	private Notification() { }

	public Notification(
		Guid id,
		Guid? tripId,
		Guid userId,
		NotificationType type,
		Guid referenceId,
		NotificationStatus status,
		string payloadJson,
		DateTime createdAt,
		DateTime? statusChangedAt
	)
	{
		Id = id;
		TripId = tripId;
		UserId = userId;
		Type = type;
		ReferenceId = referenceId;
		Status = status;
		PayloadJson = payloadJson;
		CreatedAt = createdAt;
		StatusChangedAt = statusChangedAt;
	}

	public static Notification Create(
		Guid tripId,
		Guid userId,
		NotificationType type,
		Guid referenceId,
		NotificationPayload payload
	)
	{
		var notification = new Notification
		{
			Id = Guid.CreateVersion7(),
			TripId = tripId,
			UserId = userId,
			Type = type,
			ReferenceId = referenceId,
			PayloadJson = JsonConvert.SerializeObject(payload),
			Status = NotificationStatus.Unread,
			CreatedAt = DateTime.UtcNow
		};

		notification.RaiseDomainEvent(new NotificationCreatedDomainEvent(notification));

		return notification;
	}

	public void MarkAsRead()
	{
		if (Status == NotificationStatus.Unread)
		{
			Status = NotificationStatus.Read;
			StatusChangedAt = DateTime.UtcNow;
		}
	}

	public void Resolve()
	{
		if (Status == NotificationStatus.Resolved)
			return;

		Status = NotificationStatus.Resolved;
		StatusChangedAt = DateTime.UtcNow;
	}
}
