using Microsoft.AspNetCore.Authorization;
using Trips.Domain.ValueObjects;

namespace EzTrip.Api.Attributes.ParticipantPermission;

public class ParticipantPermissionRequirement : IAuthorizationRequirement
{
	public Permission RequiredPermission { get; }

	public ParticipantPermissionRequirement(Permission permission)
	{
		RequiredPermission = permission;
	}
}
