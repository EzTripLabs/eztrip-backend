using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;
using Trips.Domain.Entities.User;

namespace Trips.Application.Auth.Commands.RefreshCommand;

public sealed record RefreshCommand(string RefreshToken) : ICommand<Result<RefreshCommandResponse>>;

public sealed record RefreshCommandResponse(string AccessToken, string RefreshToken, User User);
