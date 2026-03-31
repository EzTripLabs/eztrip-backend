using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;

namespace Trips.Application.Auth.Commands.LogoutCommand;

public sealed record LogoutCommand(string RefreshToken) : ICommand<Result>;
