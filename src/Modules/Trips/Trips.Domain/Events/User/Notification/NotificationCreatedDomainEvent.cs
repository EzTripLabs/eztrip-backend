using Trips.Domain.Primitives;

namespace Trips.Domain.Events.User.Notification;

public record NotificationCreatedDomainEvent(
	Entities.User.Notification.Notification Notification
) : IDomainEvent;
