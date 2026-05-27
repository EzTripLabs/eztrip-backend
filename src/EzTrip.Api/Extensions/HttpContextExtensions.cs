using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Trips.Domain.Entities.Trip.Participant;
using Trips.Domain.ValueObjects;
using Trips.Infrastructure.Caching;

namespace EzTrip.Api.Extensions;

public static class HttpContextExtensions
{
	private const string ParticipantContextKey = "ParticipantContext";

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

	public static Guid GetUserId(this HttpContext context) => context.User.GetId();

	public static ParticipantContext GetParticipantContext(this HttpContext context)
	{
		if (
			context.Items.TryGetValue(ParticipantContextKey, out var value)
			&& value is ParticipantContext participantContext
		)
		{
			return participantContext;
		}

		return null;
	}
}

public class ParticipantContext
{
	public Guid TripId { get; }
	public Guid UserId { get; }
	public bool IsAdmin { get; }
	public IReadOnlySet<Permission> Permissions { get; }

	public ParticipantContext(Participant participant, IEnumerable<Permission> permissions)
	{
		TripId = participant.TripId;
		UserId = participant.UserId;
		IsAdmin = participant.IsAdmin;
		Permissions = permissions.ToHashSet();
	}

	public ParticipantContext(ParticipantContextCacheDto dto)
	{
		TripId = dto.TripId;
		UserId = dto.UserId;
		IsAdmin = dto.IsAdmin;
		Permissions = dto.Permissions.ToHashSet();
	}

	public bool HasPermission(IEnumerable<Permission> requiredPermissions)
		=> IsAdmin || requiredPermissions.All(Permissions.Contains);
}
