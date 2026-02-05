using Microsoft.AspNetCore.Authorization;
using Trips.Domain.ValueObjects;

namespace EzTrip.Api.Attributes.ParticipantPermission;

public class ParticipantPermissionRequirement : IAuthorizationRequirement
{
	public bool RequireSpecificPermission { get; }
	public Permission RequiredPermission { get; }

	public ParticipantPermissionRequirement()
	{
		RequiredPermission = default;
		RequireSpecificPermission = false;
	}

	public ParticipantPermissionRequirement(Permission permission = default)
	{
		RequiredPermission = permission;
		RequireSpecificPermission = true;
	}
}
