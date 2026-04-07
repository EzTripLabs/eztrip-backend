using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;

namespace Trips.Application.Auth.Commands.ConfirmEmailCommand;

public sealed record ConfirmEmailCommand(string Token) : ICommand<Result>;
