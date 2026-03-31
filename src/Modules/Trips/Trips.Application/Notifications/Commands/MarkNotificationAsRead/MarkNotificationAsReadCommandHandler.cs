using MediatR;
using Microsoft.Extensions.Logging;
using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;
using Trips.Domain.Entities.User.Notification;
using Trips.Domain.Repositories;

namespace Trips.Application.Notifications.Commands.MarkNotificationAsRead;

public sealed class MarkNotificationAsReadCommandHandler : CommandHandler<MarkNotificationAsReadCommand>
{
	public MarkNotificationAsReadCommandHandler(ILogger logger, IUnitOfWork unitOfWork, IMediator mediator)
		: base(logger, unitOfWork, mediator) { }

	public async override Task<Result> Handle(MarkNotificationAsReadCommand request, CancellationToken cancellationToken)
	{
		var notification = await UnitOfWork.NotificationRepository.FindById(request.NotificationId);

		if (notification is null)
			return "Notification not found.";

		if (notification.UserId != request.UserId)
			return "You do not have permission to mark the notification as read.";

		if (notification.Status is not NotificationStatus.Unread)
			return Result.Success();

		notification.MarkAsRead();

		await UnitOfWork.NotificationRepository.Update(notification);

		return Result.Success();
	}
}
