using Trips.Domain.Aggregates.Trip.PackingList;

namespace EzTrip.Api.RealTime.Hubs.User.Messages.PackingList;

public sealed record PackingListUpdatedMessage(
	Guid TripId,
	Guid UserId,
	PackingListSummary PackingList
);
