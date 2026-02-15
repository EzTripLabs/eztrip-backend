using Trips.Domain.Entities.User.Notification;

namespace EzTrip.Api.Dtos.Notifications;

public record GetNotificationsResponse(IEnumerable<NotificationDto> Notifications, int UnreadCount);
