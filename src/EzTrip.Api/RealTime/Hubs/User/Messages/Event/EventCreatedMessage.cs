using Trips.Domain.Aggregates.Trip.Event;

namespace EzTrip.Api.RealTime.Hubs.User.Messages.Event;

public sealed record EventCreatedMessage(Guid TripId, EventSummary Event);
