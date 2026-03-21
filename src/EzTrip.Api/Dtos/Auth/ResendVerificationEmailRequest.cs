using System.ComponentModel.DataAnnotations;

namespace EzTrip.Api.Dtos.Auth;

public record ResendVerificationEmailRequest(
	[EmailAddress] string Email,
	string? AfterVerifyEmailRedirectToPath
);
