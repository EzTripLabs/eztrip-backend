using Trips.Domain.Entities.User.Notification;

namespace Trips.Domain.Repositories;

public interface INotificationRepository
{
	public Task Update(Notification notification);

	public Task BulkInsert(IEnumerable<Notification> notifications);

	public Task MarkAllAsRead(Guid userId);

	public Task<Notification?> FindById(Guid notificationId);

	public Task<(IEnumerable<NotificationDto> Notifications, int UnreadCount)> FindByUserIdAndTripId(
		Guid userId,
		Guid tripId,
		int page,
		int pageSize,
		NotificationStatus? status = null
	);

	public Task ResolveByReference(
		NotificationType type,
		Guid referenceId
	);
}
