using Trips.Domain.Services.User.Auth.External;

namespace Tests.Integration.Fakers;

public class FakeOAuthAvatarSyncService : IOAuthAvatarSyncService
{
	public List<(Guid UserId, string? PictureUrl)> Invocations { get; } = [];

	public Task SyncAsync(Trips.Domain.Entities.User.User user, string? pictureUrl, CancellationToken cancellationToken)
	{
		Invocations.Add((user.Id, pictureUrl));
		return Task.CompletedTask;
	}

	public void Reset() => Invocations.Clear();
}
