using EzTrip.Api.Dtos.Uploads;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Trips.Application.Uploads.Queries.GetPresignedUrl;

namespace EzTrip.Api.Controllers;

[ApiController]
[Route("uploads")]
public class UploadsController : Controller
{
	private readonly IMediator mediator;

	public UploadsController(IMediator mediator) => this.mediator = mediator;

	[HttpGet("presigned-url")]
	[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(GetPresignedUrlResponse))]
	[ProducesResponseType(StatusCodes.Status500InternalServerError)]
	public async Task<IActionResult> GetPresignedUrl(
		[FromQuery] string contentType,
		[FromQuery] long fileSize
	)
	{
		var query = new GetPresignedUrlQuery(contentType, fileSize);

		var (key, presignedUrl) = await mediator.Send(query);

		return Ok(new GetPresignedUrlResponse(presignedUrl, key));
	}
}
