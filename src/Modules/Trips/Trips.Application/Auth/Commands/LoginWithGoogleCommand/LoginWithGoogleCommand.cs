using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;
using Trips.Domain.Entities.User;

namespace Trips.Application.Auth.Commands.LoginWithGoogleCommand;

public sealed record LoginWithGoogleCommand(
	string Subject,
	string Email,
	string Name,
	string? Language,
	string? PictureUrl
) : ICommand<Result<LoginWithGoogleCommandResponse>>;

public sealed record LoginWithGoogleCommandResponse(
	string AccessToken,
	string RefreshToken,
	User User
);
