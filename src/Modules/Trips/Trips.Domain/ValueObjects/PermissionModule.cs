namespace Trips.Domain.ValueObjects;

public static class PermissionModule
{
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

	public static class Tasks
	{
		public const string Add = "Tasks.Add";
	}

	public static class Memories
	{
		public const string Add = "Memories.Add";
	}

	public static class Polls
	{
		public const string Add = "Polls.Add";
	}
}
