using Amazon;
using Amazon.S3;

namespace Trips.Infrastructure.Storage;

public static class S3ClientFactory
{
	public static IAmazonS3 Create(StorageConfig storageConfig)
	{
		var s3Config = new AmazonS3Config();

		if (!string.IsNullOrEmpty(storageConfig.ServiceUrl))
		{
			s3Config.ServiceURL = storageConfig.ServiceUrl;
			s3Config.ForcePathStyle = true;
		}
		else
		{
			s3Config.RegionEndpoint = RegionEndpoint.GetBySystemName(
				storageConfig.Region
			);
		}

		return new AmazonS3Client(
			storageConfig.AccessKey,
			storageConfig.SecretKey,
			s3Config
		);
	}
}

public class StorageConfig
{
	public string ServiceUrl { get; set; }
	public string AccessKey { get; set; }
	public string SecretKey { get; set; }
	public string Bucket { get; set; }
	public string Region { get; set; }
	public bool ForcePathStyle { get; set; }
	public bool Secure { get; set; }

	public StorageConfig() { }
}
