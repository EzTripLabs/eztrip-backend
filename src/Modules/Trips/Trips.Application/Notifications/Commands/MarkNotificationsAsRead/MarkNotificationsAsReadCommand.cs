using Trips.Application.Abstractions;

namespace Trips.Application.Notifications.Commands.MarkNotificationsAsRead;

public sealed record MarkNotificationsAsReadCommand(Guid UserId, Guid NotificationId) : ICommand<Result>;
