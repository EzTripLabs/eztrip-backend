namespace EzTrip.Api.RealTime.Hubs.User.Messages.Participant;

public sealed record AdminTransferredMessage(
	Guid TripId,
	Guid PreviousAdminId,
	Guid NewAdminId
);
