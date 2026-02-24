namespace EzTrip.Api.RealTime.Hubs.User.Messages.Participant;

public sealed record ParticipantRemovedMessage(
	Guid TripId,
	string TripName,
	Guid RemovedUserId,
	Guid RemovedByUserId
);
