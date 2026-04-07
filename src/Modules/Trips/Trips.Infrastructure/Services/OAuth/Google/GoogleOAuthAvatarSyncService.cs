using Microsoft.Extensions.Logging;
using Trips.Domain.Entities.User;
using Trips.Domain.Repositories;
using Trips.Domain.Services.User.Auth.External;

namespace Trips.Infrastructure.Services.OAuth.Google;

public class GoogleOAuthAvatarSyncService : IOAuthAvatarSyncService
{
	private readonly HttpClient httpClient;
	private readonly IUnitOfWork unitOfWork;
	private readonly ILogger<GoogleOAuthAvatarSyncService> logger;

	public GoogleOAuthAvatarSyncService(
		HttpClient httpClient,
		IUnitOfWork unitOfWork,
		ILogger<GoogleOAuthAvatarSyncService> logger
	)
	{
		this.httpClient = httpClient;
		this.unitOfWork = unitOfWork;
		this.logger = logger;
	}

	public async Task SyncAsync(User user, string? pictureUrl, CancellationToken cancellationToken = default)
	{
		if (string.IsNullOrWhiteSpace(pictureUrl))
			return;

		using (var response = await httpClient.GetAsync(pictureUrl, cancellationToken))
		{
			if (!response.IsSuccessStatusCode)
			{
				logger.LogWarning(
					"Google avatar download failed for user {UserId} with status code {StatusCode}",
					user.Id,
					response.StatusCode
				);
				return;
			}

			var contentType = response.Content.Headers.ContentType?.MediaType ?? "image/jpeg";
			var extension = GetFileExtension(contentType);
			var avatarPath = $"users/{user.Id}/avatar/google-oauth{extension}";

			await using (var stream = await response.Content.ReadAsStreamAsync(cancellationToken))
			{
				await unitOfWork.StorageRepository.UploadAsync(
					avatarPath,
					stream,
					contentType,
					cancellationToken
				);
			}

			user.UpdateAvatarPath(avatarPath);

			await unitOfWork.UserRepository.Update(user);
		}
	}

	private static string GetFileExtension(string contentType) => contentType.ToLowerInvariant() switch
	{
		"image/png" => ".png",
		"image/webp" => ".webp",
		"image/gif" => ".gif",
		_ => ".jpg",
	};
}
