using Trips.Domain.Entities.User.Notification;

namespace EzTrip.Api.RealTime.Hubs.User.Messages.Notification;

internal sealed record NotificationCreatedMessage(
	NotificationDto Notification
);
