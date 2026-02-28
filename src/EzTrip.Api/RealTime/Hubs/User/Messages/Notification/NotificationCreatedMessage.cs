using Trips.Domain.Entities.User.Notification;

namespace EzTrip.Api.RealTime.Hubs.User.Messages.Notification;

public sealed record NotificationCreatedMessage(
	NotificationDto Notification,
	Guid? TripId
);
