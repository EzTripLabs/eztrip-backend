using Trips.Application.Abstractions;

namespace Trips.Application.Auth.Commands.LoginCommand;

public record LoginCommand(string Email, string Password) : ICommand<Result<LoginCommandResponse>>;

public record LoginCommandResponse(string AccessToken, string RefreshToken);
