using EzTrip.Api.Extensions;
using Microsoft.AspNetCore.Authorization;

namespace EzTrip.Api.Attributes.ParticipantPermission;

public class ParticipantPermissionHandler
	: AuthorizationHandler<ParticipantPermissionRequirement>
{
	protected override Task HandleRequirementAsync(
		AuthorizationHandlerContext context,
		ParticipantPermissionRequirement requirement
	)
	{
		if (context.Resource is not HttpContext httpContext)
			return Task.CompletedTask;

		var participantContext = httpContext.GetParticipantContext();

		if (participantContext is null)
			return Task.CompletedTask;

		if (requirement.RequireSpecificPermission is false)
		{
			context.Succeed(requirement);
			return Task.CompletedTask;
		}

		if (participantContext.IsAdmin)
		{
			context.Succeed(requirement);
			return Task.CompletedTask;
		}

		if (participantContext.HasPermission([requirement.RequiredPermission]))
		{
			context.Succeed(requirement);
		}

		return Task.CompletedTask;
	}
}
