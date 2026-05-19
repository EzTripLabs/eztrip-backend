using Trips.Domain.Aggregates.Trip;

namespace EzTrip.Api.RealTime.Hubs.User.Messages.Trip;

public sealed record TripUpdatedMessage(TripSummary TripSummary);
