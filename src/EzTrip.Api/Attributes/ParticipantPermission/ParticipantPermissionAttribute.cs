using Microsoft.AspNetCore.Authorization;
using Trips.Domain.ValueObjects;

namespace EzTrip.Api.Attributes.ParticipantPermission;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = true)]
public class ParticipantPermissionAttribute : AuthorizeAttribute
{
	public const string PolicyPrefix = "ParticipantPermission:";

	public ParticipantPermissionAttribute()
	{
		Policy = PolicyPrefix + "NoRequireSpecificPermission";
	}

	public ParticipantPermissionAttribute(string module, string value = PermissionValue.True)
	{
		Policy = PolicyPrefix + module + ':' + value;
	}
}
