using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Trips.Domain.Repositories;
using Trips.Domain.Services.Media;

namespace EzTrip.Api.Controllers;

[ApiController]
[Route("media")]
public class MediaController : ControllerBase
{
	private readonly MediaService mediaService;

	public MediaController(IUnitOfWork unitOfWork)
	{
		mediaService = new MediaService(unitOfWork);
	}

	[HttpGet("users/{userId:guid}/avatar")]
	[AllowAnonymous]
	public async Task<IActionResult> GetUserAvatar(Guid userId)
	{
		var presignedUrl = await mediaService.GetUserAvatarUrl(userId);

		if (presignedUrl is null)
			return NotFound();

		return Redirect(presignedUrl);
	}
}
