namespace EzTrip.Api.RealTime.Hubs.User.Messages.Event;

public sealed record EventDeletedMessage(Guid EventId, Guid TripId);
