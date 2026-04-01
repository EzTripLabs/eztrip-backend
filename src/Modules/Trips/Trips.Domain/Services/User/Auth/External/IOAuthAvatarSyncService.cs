namespace Trips.Domain.Services.User.Auth.External;

public interface IOAuthAvatarSyncService
{
	public Task SyncAsync(
		Entities.User.User user,
		string? pictureUrl,
		CancellationToken cancellationToken = default
	);
}
