using Trips.Application.Abstractions;

namespace Trips.Application.Uploads.Queries.GetPresignedUrl;

public record GetPresignedUrlQuery(
	string ContentType,
	long FileSize
) : IQuery<(string key, string presignedUrl)>;
