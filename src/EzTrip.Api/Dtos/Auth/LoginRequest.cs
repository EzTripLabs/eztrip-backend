using System.ComponentModel.DataAnnotations;

namespace EzTrip.Api.Dtos.Auth;

public record LoginRequest(
	[EmailAddress] string Email,
	[MinLength(8)] string Password
);
