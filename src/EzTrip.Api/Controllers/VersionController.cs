using System.Reflection;
using Microsoft.AspNetCore.Mvc;

namespace EzTrip.Api.Controllers;

[ApiController]
[Route("version")]
public class VersionController : ControllerBase
{
	[HttpGet]
	[ProducesResponseType(StatusCodes.Status200OK)]
	public IActionResult Get()
	{
		var assembly = Assembly.GetExecutingAssembly();
		var infoVersion = assembly
			.GetCustomAttribute<AssemblyInformationalVersionAttribute>()
			?.InformationalVersion;

		var parts = infoVersion?.Split('+');
		var version = parts?[0] ?? assembly.GetName().Version?.ToString() ?? "unknown";
		var commit = parts?.Length > 1 ? parts[1] : null;

		return Ok(new
		{
			version,
			commit
		});
	}
}
