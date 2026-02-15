namespace Trips.Domain.Entities.User.Notification;

public record NotificationPayload(
	string Title = "",
	string Description = "",
	Dictionary<string, string> Parameters = default,
	NotificationVisual Visual = default
);

public record NotificationVisual(
	IReadOnlyList<NotificationActor> Actors
);

public record NotificationActor(
	NotificationActorType Type,
	NotificationActorVisual Visual,
	Guid? Id = default,
	string? DisplayName = default
);

public record NotificationActorVisual(
	NotificationVisualType VisualType,
	string? Value // url, icon name, emoji, etc
);

public enum NotificationActorType
{
	User = 1,
}

public enum NotificationVisualType
{
	AvatarUrl = 1,
}
