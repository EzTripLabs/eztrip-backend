using Newtonsoft.Json;

namespace Trips.Domain.Entities.User.Notification;

public class NotificationDto
{
	public Guid Id { get; private set; }
	public Guid ReferenceId { get; private set; }
	public NotificationType Type { get; private set; }
	public NotificationStatus Status { get; private set; }
	public string Title { get; private set; } = string.Empty;
	public string Description { get; private set; } = string.Empty;
	public Dictionary<string, string>? Parameters { get; private set; } = new();
	public NotificationVisual? Visual { get; private set; }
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
			Parameters = payload?.Parameters;
			Visual = payload?.Visual;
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
