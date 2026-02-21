using Trips.Domain.Aggregates.Trip;

namespace EzTrip.Api.RealTime.Hubs.User.Messages.AccessRequest;

public record AccessRequestAcceptedMessage(
	Guid AccessRequestId,
	Guid ReviewerId,
	Guid RequesterId,
	TripSummary TripSummary
);
