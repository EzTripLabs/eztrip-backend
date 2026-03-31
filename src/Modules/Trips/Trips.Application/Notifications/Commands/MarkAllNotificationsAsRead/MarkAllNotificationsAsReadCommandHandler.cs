using MediatR;
using Microsoft.Extensions.Logging;
using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;
using Trips.Domain.Repositories;

namespace Trips.Application.Notifications.Commands.MarkAllNotificationsAsRead;

public sealed class MarkAllNotificationsAsReadCommandHandler : CommandHandler<MarkAllNotificationsAsReadCommand>
{
	public MarkAllNotificationsAsReadCommandHandler(ILogger logger, IUnitOfWork unitOfWork, IMediator mediator)
		: base(logger, unitOfWork, mediator) { }

	public async override Task<Result> Handle(MarkAllNotificationsAsReadCommand request, CancellationToken cancellationToken)
	{
		await UnitOfWork.NotificationRepository.MarkAllAsRead(request.UserId);

		return Result.Success();
	}
}
