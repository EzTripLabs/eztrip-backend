using System.ComponentModel.DataAnnotations;

namespace EzTrip.Api.Dtos.Auth;

public record RegisterRequest(
	[MinLength(2)] string Name,
	[EmailAddress] string Email,
	[MinLength(8)] string Password,
	string? AfterVerifyEmailRedirectToPath
);
