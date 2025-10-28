using Trips.Application.Abstractions;

namespace Trips.Application.Auth.Commands.RegisterCommand;

public record RegisterCommand(
	string Name,
	string Email,
	string Password
) : ICommand<Response<Guid>>;
