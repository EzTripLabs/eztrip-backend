using System.Net.Mime;
using Trips.Application.Abstractions;
using Trips.Domain.Repositories;

namespace Trips.Application.Uploads.Queries.GetPresignedUrl;

public class GetPresignedUrlQueryHandler : IQueryHandler<GetPresignedUrlQuery, (string key, string presignedUrl)>
{
	private readonly IUnitOfWork unitOfWork;

	public GetPresignedUrlQueryHandler(IUnitOfWork unitOfWork) => this.unitOfWork = unitOfWork;

	public async Task<(string key, string presignedUrl)> Handle(GetPresignedUrlQuery request, CancellationToken cancellationToken)
	{
		var now = DateTime.UtcNow;

		var key = $"temp/{now.Year}/{now.Month}/{now.Day}/{now.Hour}/{now.Minute}/{Guid.CreateVersion7()}";

		var presignedUpload = await unitOfWork.StorageRepository.GeneratePresignedUploadAsync(key, request.ContentType, request.FileSize);

		return (key, presignedUpload);
	}
}
