namespace Trips.Domain.ValueObjects;

public static class DefaultPermissions
{
	public static IEnumerable<Permission> ForAdmin() => [
		new Permission(PermissionModule.Invitations.AcceptInvitations, PermissionValue.True),
		new Permission(PermissionModule.Invitations.InviteOtherParticipants, PermissionValue.True),
		new Permission(PermissionModule.Events.Add, PermissionValue.True),
		new Permission(PermissionModule.Expenses.Add, PermissionValue.True),
		new Permission(PermissionModule.Tasks.Add, PermissionValue.True),
		new Permission(PermissionModule.Memories.Add, PermissionValue.True),
		new Permission(PermissionModule.Polls.Add, PermissionValue.True),
	];

	public static IEnumerable<Permission> ForCommonParticipant() => [
		new Permission(PermissionModule.Invitations.AcceptInvitations, PermissionValue.False),
		new Permission(PermissionModule.Invitations.InviteOtherParticipants, PermissionValue.False),
		new Permission(PermissionModule.Events.Add, PermissionValue.True),
		new Permission(PermissionModule.Expenses.Add, PermissionValue.True),
		new Permission(PermissionModule.Tasks.Add, PermissionValue.True),
		new Permission(PermissionModule.Memories.Add, PermissionValue.True),
		new Permission(PermissionModule.Polls.Add, PermissionValue.True),
	];
}
