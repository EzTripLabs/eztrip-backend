namespace EzTrip.Api.RealTime.Hubs.User.Messages.AccessRequest;

public record AccessRequestRejectedMessage(
	Guid AccessRequestId,
	Guid ReviewerId,
	Guid RequesterId,
	Guid TripId,
	string TripName
);
