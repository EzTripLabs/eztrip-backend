using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace EzTrip.Api.Extensions;

public static class HttpContextExtensions
{
	public static Guid GetId(this ClaimsPrincipal user)
	{
		var userId = user.FindFirst(JwtRegisteredClaimNames.Sub)?.Value
			?? user.FindFirst(ClaimTypes.NameIdentifier)?.Value;

		if (Guid.TryParse(userId, out var guid))
		{
			return guid;
		}

		return Guid.Empty;
	}

	public static string GetName(this ClaimsPrincipal user)
	{
		return user.FindFirst(JwtRegisteredClaimNames.Name)?.Value ?? string.Empty;
	}

	public static string GetEmail(this ClaimsPrincipal user)
	{
		return user.FindFirst(JwtRegisteredClaimNames.Email)?.Value
			?? user.FindFirst(ClaimTypes.Email)?.Value; ;
	}
}
