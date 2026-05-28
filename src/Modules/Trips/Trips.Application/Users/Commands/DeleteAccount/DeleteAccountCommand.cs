using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;

namespace Trips.Application.Users.Commands.DeleteAccount;

public sealed record DeleteAccountCommand(Guid UserId) : ICommand<Result>;
