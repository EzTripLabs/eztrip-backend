using Trips.Domain.Entities.User.Notification;

namespace Trips.Domain.Repositories;

public interface INotificationRepository
{
	public Task BulkInsert(IEnumerable<Notification> notifications);

	public Task<Notification?> FindById(Guid notificationId);

	public Task<IEnumerable<Notification>> FindByUserId(
		Guid userId,
		NotificationStatus? status = null
	);

	public Task<IEnumerable<Notification>> FindByUserIdAndTripId(
		Guid userId,
		Guid tripId,
		NotificationStatus? status = null
	);

	public Task ResolveByReference(
		NotificationType type,
		Guid referenceId
	);
}
