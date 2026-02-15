using Trips.Application.Abstractions;
using Trips.Domain.Entities.User.Notification;
using Trips.Domain.Repositories;

namespace Trips.Application.Notifications.Queries.FindTripNotifications;

public sealed class FindTripNotificationsQueryHandler : IQueryHandler<FindTripNotificationsQuery, (IEnumerable<NotificationDto> Notifications, int UnreadCount)>
{
	private readonly IUnitOfWork unitOfWork;

	public FindTripNotificationsQueryHandler(IUnitOfWork unitOfWork)
	{
		this.unitOfWork = unitOfWork;
	}

	public async Task<(IEnumerable<NotificationDto> Notifications, int UnreadCount)> Handle(FindTripNotificationsQuery request, CancellationToken cancellationToken)
	{
		var result = await unitOfWork.NotificationRepository.FindByUserIdAndTripId(
			request.UserId,
			request.TripId,
			request.Page,
			request.PageSize,
			request.Status
		);

		return result;
	}
}
