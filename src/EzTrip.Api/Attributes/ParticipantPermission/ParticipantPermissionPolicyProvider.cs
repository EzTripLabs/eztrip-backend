using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using Trips.Domain.ValueObjects;

namespace EzTrip.Api.Attributes.ParticipantPermission;

public class ParticipantPermissionPolicyProvider : IAuthorizationPolicyProvider
{
	private readonly DefaultAuthorizationPolicyProvider fallback;

	public ParticipantPermissionPolicyProvider(IOptions<AuthorizationOptions> options)
	{
		fallback = new DefaultAuthorizationPolicyProvider(options);
	}

	public Task<AuthorizationPolicy> GetDefaultPolicyAsync()
		=> fallback.GetDefaultPolicyAsync();

	public Task<AuthorizationPolicy?> GetFallbackPolicyAsync()
		=> fallback.GetFallbackPolicyAsync();

	public Task<AuthorizationPolicy?> GetPolicyAsync(string policyName)
	{
		if (!policyName.StartsWith(ParticipantPermissionAttribute.PolicyPrefix))
			return fallback.GetPolicyAsync(policyName);

		var permissionPolicy = policyName.Substring(ParticipantPermissionAttribute.PolicyPrefix.Length).Split(":");

		if (permissionPolicy.FirstOrDefault() == "NoRequireSpecificPermission")
		{
			var noRequireSpecificPermissionRequirement = new ParticipantPermissionRequirement();

			var noRequirementPolicy = new AuthorizationPolicyBuilder()
				.AddRequirements(noRequireSpecificPermissionRequirement)
				.Build();

			return Task.FromResult<AuthorizationPolicy?>(noRequirementPolicy);
		}

		var permissionModule = permissionPolicy.FirstOrDefault();

		var permissionValue = permissionPolicy.LastOrDefault();

		if (string.IsNullOrWhiteSpace(permissionModule) || string.IsNullOrWhiteSpace(permissionValue))
			return Task.FromResult<AuthorizationPolicy?>(null);

		var permission = new Permission(permissionModule, permissionValue);

		var permissionRequirement = new ParticipantPermissionRequirement(permission);

		var policy = new AuthorizationPolicyBuilder()
			.AddRequirements(permissionRequirement)
			.Build();

		return Task.FromResult<AuthorizationPolicy?>(policy);
	}
}
