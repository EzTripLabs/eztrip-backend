using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;
using Trips.Domain.Aggregates.User;

namespace Trips.Application.Users.Commands.UpdateProfile;

public sealed record UpdateUserProfileCommand(
	Guid UserId,
	string Name,
	string? AvatarImageTempPath,
	string AvatarColor,
	bool AvatarDeleteImage
) : ICommand<Result<UserSummary>>;
