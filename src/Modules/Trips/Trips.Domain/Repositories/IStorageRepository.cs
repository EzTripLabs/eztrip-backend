namespace Trips.Domain.Repositories;

public interface IStorageRepository
{
	public Task UploadAsync(
		string key,
		Stream content,
		string contentType,
		CancellationToken cancellationToken = default
	);

	public Task<string> GeneratePresignedGetAsync(
		string key,
		TimeSpan? expiresIn = null,
		string? cacheControl = null,
		CancellationToken cancellationToken = default
	);

	public Task<string> GeneratePresignedUploadAsync(
		string key,
		string contentType,
		long fileSize,
		CancellationToken cancellationToken = default
	);

	public Task MoveAsync(
		string sourceKey,
		string destinationKey,
		CancellationToken cancellationToken = default
	);

	public Task DeleteAsync(
		string key,
		CancellationToken cancellationToken = default
	);
}


public sealed record PresignedUploadRequest(
	string Key,
	string ContentType,
	long FileSize
);
