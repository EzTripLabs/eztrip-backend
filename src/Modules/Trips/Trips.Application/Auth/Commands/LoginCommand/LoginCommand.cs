using Trips.Application.Abstractions;
using Trips.Domain.Entities.User;

namespace Trips.Application.Auth.Commands.LoginCommand;

public record LoginCommand(string Email, string Password) : ICommand<Result<LoginCommandResponse>>;

public record LoginCommandResponse(string AccessToken, string RefreshToken, User User);
