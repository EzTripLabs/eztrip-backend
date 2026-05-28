using Amazon.S3;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;
using Trips.Infrastructure.Storage;

namespace EzTrip.Api.HealthChecks;

public class S3HealthCheck : IHealthCheck
{
	private readonly IAmazonS3 s3Client;
	private readonly StorageConfig storageConfig;

	public S3HealthCheck(IAmazonS3 s3Client, IOptions<StorageConfig> storageConfig)
	{
		this.s3Client = s3Client;
		this.storageConfig = storageConfig.Value;
	}

	public async Task<HealthCheckResult> CheckHealthAsync(
		HealthCheckContext context,
		CancellationToken cancellationToken = default)
	{
		try
		{
			var response = await s3Client.ListBucketsAsync(cancellationToken);
			var bucketExists = response.Buckets.Any(b => b.BucketName == storageConfig.Bucket);

			if (!bucketExists)
				return HealthCheckResult.Degraded($"Bucket '{storageConfig.Bucket}' not found");

			return HealthCheckResult.Healthy();
		}
		catch (Exception ex)
		{
			return HealthCheckResult.Unhealthy("S3/MinIO is not reachable", ex);
		}
	}
}
