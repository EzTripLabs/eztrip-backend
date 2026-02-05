using Newtonsoft.Json;
using Trips.Domain.Events.User.Notification;
using Trips.Domain.Primitives;

namespace Trips.Domain.Entities.User.Notification;

public enum NotificationType
{
	TripAccessRequest = 1,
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

public record NotificationPayload(
	string Title,
	string Description,
	Dictionary<string, string> Parameters
);

public class NotificationDto
{
	public Guid Id { get; private set; }
	public Guid ReferenceId { get; private set; }
	public NotificationType Type { get; private set; }
	public NotificationStatus Status { get; private set; }
	public string Title { get; private set; } = string.Empty;
	public string Description { get; private set; } = string.Empty;
	public Dictionary<string, string> Parameters { get; private set; } = new();
	public DateTime CreatedAt { get; private set; }

	public NotificationDto(
		Guid id,
		Guid referenceId,
		NotificationType type,
		NotificationStatus status,
		string payloadJson,
		DateTime createdAt
	)
	{
		Id = id;
		ReferenceId = referenceId;
		Type = type;
		Status = status;
		CreatedAt = createdAt;

		var payload = JsonConvert.DeserializeObject<NotificationPayload>(payloadJson);

		if (payload is not null)
		{
			Title = payload.Title;
			Description = payload.Description;
			Parameters = payload.Parameters;
		}
	}

	public NotificationDto(Notification notification) : this(
		notification.Id,
		notification.ReferenceId,
		notification.Type,
		notification.Status,
		notification.PayloadJson,
		notification.CreatedAt
	)
	{

	}
}
