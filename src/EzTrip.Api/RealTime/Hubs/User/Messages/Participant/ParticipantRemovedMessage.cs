namespace EzTrip.Api.RealTime.Hubs.User.Messages.Participant;

public sealed record ParticipantRemovedMessage(
	Guid TripId,
	Guid RemovedUserId,
	Guid RemovedByUserId
);
