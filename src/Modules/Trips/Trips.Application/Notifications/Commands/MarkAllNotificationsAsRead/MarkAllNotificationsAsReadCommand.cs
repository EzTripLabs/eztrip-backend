using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;

namespace Trips.Application.Notifications.Commands.MarkAllNotificationsAsRead;

public sealed record MarkAllNotificationsAsReadCommand(Guid UserId) : ICommand<Result>;
