using Trips.Application.Abstractions;

namespace Trips.Application.Auth.Commands.ResendVerificationEmailCommand;

public sealed record ResendVerificationEmailCommand(string Email) : ICommand<Result>;
