using Trips.Domain.Aggregates.Trip.Invitation;

namespace EzTrip.Api.RealTime.Hubs.User.Messages.AccessRequest;

public sealed record AccessRequestedMessage(
	Guid TripId,
	AccessRequestSummary AccessRequestSummary
);
