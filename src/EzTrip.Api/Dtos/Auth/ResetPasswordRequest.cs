using System.ComponentModel.DataAnnotations;

namespace EzTrip.Api.Dtos.Auth;

public record ResetPasswordRequest(
	[Required] string Token,
	[MinLength(8)] string NewPassword
);
