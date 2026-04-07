using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;

namespace Trips.Application.Auth.Commands.ResetPasswordCommand;

public sealed record ResetPasswordCommand(string Token, string NewPassword) : ICommand<Result>;
