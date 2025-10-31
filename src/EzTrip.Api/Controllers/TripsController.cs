using EzTrip.Api.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EzTrip.Api.Controllers;

[ApiController]
[Route("trips")]
public class TripsController : ControllerBase
{
	[HttpGet("private")]
	[Authorize]
	public IActionResult GetPrivate()
	{
		var userId = User.GetId();
		var userName = User.GetName();
		var userEmail = User.GetEmail();

		return Ok(new { message = "Acesso autorizado ✅", userId, userName, userEmail });
	}
}
