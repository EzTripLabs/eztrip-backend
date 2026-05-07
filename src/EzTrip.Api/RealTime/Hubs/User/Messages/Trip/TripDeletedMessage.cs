namespace EzTrip.Api.RealTime.Hubs.User.Messages.Trip;

public sealed record TripDeletedMessage(
	Guid TripId,
	string TripName,
	Guid DeletedByUserId
);
