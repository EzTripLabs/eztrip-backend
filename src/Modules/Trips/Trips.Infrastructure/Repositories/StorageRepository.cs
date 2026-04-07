using Amazon.S3;
using Amazon.S3.Model;
using Trips.Domain.Repositories;
using Trips.Infrastructure.Storage;

namespace Trips.Infrastructure.Repositories;

public class StorageRepository : IStorageRepository
{
	private readonly IAmazonS3 client;
	private readonly StorageConfig config;
	private readonly string bucket;

	public StorageRepository(
		IAmazonS3 s3,
		StorageConfig storageConfig
	)
	{
		client = s3;
		config = storageConfig;
		bucket = storageConfig.Bucket;
	}

	public Task UploadAsync(
		string key,
		Stream content,
		string contentType,
		CancellationToken cancellationToken = default
	)
	{
		var request = new PutObjectRequest
		{
			BucketName = bucket,
			Key = key,
			InputStream = content,
			ContentType = contentType,
			AutoCloseStream = false
		};

		return client.PutObjectAsync(request, cancellationToken);
	}

	public async Task<string> GeneratePresignedGetAsync(
		string key,
		TimeSpan? expiresIn = null,
		string? cacheControl = null,
		CancellationToken cancellationToken = default
	)
	{
		var request = new GetPreSignedUrlRequest
		{
			BucketName = bucket,
			Key = key,
			Verb = HttpVerb.GET,
			Expires = DateTime.UtcNow.Add(expiresIn ?? TimeSpan.FromMinutes(10)),
			Protocol = config.Secure ? Protocol.HTTPS : Protocol.HTTP
		};

		if (!string.IsNullOrWhiteSpace(cacheControl))
		{
			request.ResponseHeaderOverrides = new ResponseHeaderOverrides
			{
				CacheControl = cacheControl
			};
		}

		var presigned = await client.GetPreSignedURLAsync(request);

		return presigned;
	}


	public async Task<string> GeneratePresignedUploadAsync(
		string key,
		string contentType,
		long fileSize,
		CancellationToken cancellationToken = default
	)
	{
		var request = new GetPreSignedUrlRequest
		{
			BucketName = bucket,
			Key = key,
			Verb = HttpVerb.PUT,
			ContentType = contentType,
			Expires = DateTime.UtcNow.AddMinutes(10),
			Protocol = config.Secure ? Protocol.HTTPS : Protocol.HTTP
		};

		var presigned = await client.GetPreSignedURLAsync(request);

		return presigned;
	}

	public async Task MoveAsync(
		string sourceKey,
		string destinationKey,
		CancellationToken cancellationToken = default
	)
	{
		var copyObjectRequest = new CopyObjectRequest
		{
			SourceBucket = bucket,
			SourceKey = sourceKey,
			DestinationBucket = bucket,
			DestinationKey = destinationKey
		};

		await client.CopyObjectAsync(copyObjectRequest, cancellationToken);

		await client.DeleteObjectAsync(bucket, sourceKey, cancellationToken);
	}

	public Task DeleteAsync(string key, CancellationToken cancellationToken = default)
		=> client.DeleteObjectAsync(bucket, key, cancellationToken);
}
