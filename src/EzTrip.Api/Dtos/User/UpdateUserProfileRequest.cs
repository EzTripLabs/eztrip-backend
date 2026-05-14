namespace EzTrip.Api.Dtos.User;

public sealed record UpdateUserProfileRequest(string Name, UpdateUserProfileAvatar Avatar);

public sealed record UpdateUserProfileAvatar(string? ImageTempPath, string Color, bool DeleteImage);
