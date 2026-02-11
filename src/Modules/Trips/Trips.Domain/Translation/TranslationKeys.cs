namespace Trips.Domain.Translation;

public static class TranslationKeys
{
	public static class Notifications
	{
		public static class TripAccessRequest
		{
			public const string Title = "New trip access request";
			public const string Description = "{{requesterName}} wants to join this trip. Approve or reject the request.";
		}

		public static class ParticipantJoined
		{
			public const string Title = "New participant joined the trip";
			public const string Description = "{{participantName}} has joined the trip.";
		}

		public static class ParticipantRemoved
		{
			public const string Title = "Participant removed from the trip";
			public const string Description = "{{removedByName}} removed {{removedParticipantName}} from the trip.";
		}
	}
}
