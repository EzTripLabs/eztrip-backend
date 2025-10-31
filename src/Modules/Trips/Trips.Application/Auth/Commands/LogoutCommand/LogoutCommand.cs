using Trips.Application.Abstractions;

namespace Trips.Application.Auth.Commands.LogoutCommand;

public record LogoutCommand(string RefreshToken) : ICommand<Result>;
