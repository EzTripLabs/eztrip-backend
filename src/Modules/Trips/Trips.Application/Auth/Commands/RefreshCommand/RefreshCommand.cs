using Trips.Application.Abstractions;
using Trips.Domain.Entities.User;

namespace Trips.Application.Auth.Commands.RefreshCommand;

public record RefreshCommand(string RefreshToken) : ICommand<Result<RefreshCommandResponse>>;

public record RefreshCommandResponse(string AccessToken, string RefreshToken, User User);
