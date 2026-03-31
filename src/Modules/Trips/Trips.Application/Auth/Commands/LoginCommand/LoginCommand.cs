using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;
using Trips.Domain.Entities.User;

namespace Trips.Application.Auth.Commands.LoginCommand;

public sealed record LoginCommand(string Email, string Password) : ICommand<Result<LoginCommandResponse>>;

public sealed record LoginCommandResponse(string AccessToken, string RefreshToken, User User);
