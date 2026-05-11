namespace Trips.Domain.ValueObjects;

public static class DefaultPermissions
{
	public static IEnumerable<Permission> ForAdmin() => [
		new Permission(PermissionModule.Trip.Edit, PermissionValue.True),
		new Permission(PermissionModule.Invitations.AcceptInvitations, PermissionValue.True),
		new Permission(PermissionModule.Invitations.InviteOtherParticipants, PermissionValue.True),
		new Permission(PermissionModule.Events.Add, PermissionValue.True),
		new Permission(PermissionModule.Expenses.Add, PermissionValue.True),
	];

	public static IEnumerable<Permission> ForCommonParticipant() => [
		new Permission(PermissionModule.Trip.Edit, PermissionValue.False),
		new Permission(PermissionModule.Invitations.AcceptInvitations, PermissionValue.False),
		new Permission(PermissionModule.Invitations.InviteOtherParticipants, PermissionValue.False),
		new Permission(PermissionModule.Events.Add, PermissionValue.True),
		new Permission(PermissionModule.Expenses.Add, PermissionValue.True),
	];
}
