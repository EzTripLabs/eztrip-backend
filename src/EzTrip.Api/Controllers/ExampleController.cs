using Microsoft.AspNetCore.Mvc;

namespace EzTrip.Api.Controllers;

[ApiController]
[Route("examples")]
public class ExampleController : ControllerBase
{
	[HttpGet]
	public async Task<IActionResult> Get()
	{
		return Ok("Hello World!");
	}
}
