using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;

namespace Trips.Application.Auth.Commands.ForgotPasswordCommand;

public sealed record ForgotPasswordCommand(string Email) : ICommand<Result>;
