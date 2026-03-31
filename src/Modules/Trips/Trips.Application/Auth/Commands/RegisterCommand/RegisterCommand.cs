using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;

namespace Trips.Application.Auth.Commands.RegisterCommand;

public sealed record RegisterCommand(
	string Name,
	string Email,
	string Password,
	string AfterVerifyEmailRedirectToPath,
	string Language
) : ICommand<Result<Guid>>;
