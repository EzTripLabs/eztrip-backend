namespace Trips.Domain.ValueObjects;

public static class PermissionModule
{
	public static class Trip
	{
		public const string Edit = "Trip.Edit";
	}

	public static class Invitations
	{
		public const string InviteOtherParticipants = "Invitations.InviteOtherParticipants";
		public const string AcceptInvitations = "Invitations.AcceptInvitations";
	}

	public static class Events
	{
		public const string Add = "Events.Add";
	}

	public static class Expenses
	{
		public const string Add = "Expenses.Add";
	}
}
