using EzTrip.Api.Dtos.Uploads;
using Microsoft.AspNetCore.Mvc;
using Trips.Domain.Repositories;

namespace EzTrip.Api.Controllers;

[ApiController]
[Route("uploads")]
public class UploadsController : Controller
{
	[HttpGet("presigned-url")]
	[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(GetPresignedUrlResponse))]
	[ProducesResponseType(StatusCodes.Status500InternalServerError)]
	public async Task<IActionResult> GetPresignedUrl(
		[FromQuery] string contentType,
		[FromQuery] long fileSize,
		[FromServices] IUnitOfWork unitOfWork
	)
	{
		var now = DateTime.UtcNow;

		var key = $"temp/{now.Year}/{now.Month}/{now.Day}/{now.Hour}/{now.Minute}/{Guid.NewGuid()}";

		var presignedUpload = await unitOfWork.StorageRepository.GeneratePresignedUploadAsync(key, contentType, fileSize);

		return Ok(new GetPresignedUrlResponse(presignedUpload, key));
	}
}
