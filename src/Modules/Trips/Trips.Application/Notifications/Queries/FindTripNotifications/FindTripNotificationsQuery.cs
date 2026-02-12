using Trips.Application.Abstractions;
using Trips.Domain.Entities.User.Notification;

namespace Trips.Application.Notifications.Queries.FindTripNotifications;

public sealed record FindTripNotificationsQuery(
	Guid UserId,
	Guid TripId,
	int Page,
	int PageSize,
	NotificationStatus? Status = null
) : IQuery<(IEnumerable<NotificationDto> Notifications, int UnreadCount)>;
