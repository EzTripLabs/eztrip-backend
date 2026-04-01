using System.ComponentModel.DataAnnotations;

namespace EzTrip.Api.Dtos.Auth;

public record LoginRequest(
	[EmailAddress] string Email,
	[Required] string Password
);
