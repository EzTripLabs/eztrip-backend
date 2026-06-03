using Trips.Domain.Aggregates.Trip.Participant;

namespace EzTrip.Api.RealTime.Hubs.User.Messages.Budget;

public sealed record ParticipantBudgetUpdatedMessage(Guid TripId, ParticipantBudgetSummary Budget);
