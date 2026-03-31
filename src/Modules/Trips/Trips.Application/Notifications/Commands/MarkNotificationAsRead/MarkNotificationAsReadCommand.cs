using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;

namespace Trips.Application.Notifications.Commands.MarkNotificationAsRead;

public sealed record MarkNotificationAsReadCommand(Guid UserId, Guid NotificationId) : ICommand<Result>;
