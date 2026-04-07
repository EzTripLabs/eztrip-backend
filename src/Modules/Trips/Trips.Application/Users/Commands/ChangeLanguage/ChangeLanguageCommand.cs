using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;

namespace Trips.Application.Users.Commands.ChangeLanguage;

public record ChangeLanguageCommand(Guid UserId, string Language) : ICommand<Result>;
