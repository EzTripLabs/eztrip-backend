using Microsoft.AspNetCore.Mvc;
using Shared.Kernel.Email.Abstractions;
using Shared.Kernel.Email.Configuration;
using Shared.Kernel.Email.Security;
using Shared.Kernel.Settings;

namespace EzTrip.Api.Controllers;

[ApiController]
[Route("email")]
public class EmailUnsubscribeController : ControllerBase
{
    [HttpGet("unsubscribe")]
    public async Task<IActionResult> Unsubscribe(
        [FromQuery] string email,
        [FromQuery] string token,
        [FromServices] IEmailUnsubscribeRepository repository,
        [FromServices] EmailUnsubscribeTokenGenerator tokenGenerator,
        [FromServices] EmailUnsubscribeSettings settings,
        [FromServices] AppSettings appSettings)
    {
        if (!tokenGenerator.ValidateToken(email, token))
            return BadRequest("Invalid or expired link.");

        await repository.InsertUnsubscribeAsync(email, cancellationToken: HttpContext.RequestAborted);

        var redirectUrl = $"{appSettings.UrlSettings.FrontendOrigin}{settings.ConfirmationRedirectPath}";
        return Redirect(redirectUrl);
    }
}
