namespace Trips.Domain.Repositories;

public interface IStorageRepository
{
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
