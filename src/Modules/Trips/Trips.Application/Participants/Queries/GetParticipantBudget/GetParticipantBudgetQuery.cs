using Trips.Application.Abstractions;
using Trips.Domain.Aggregates.Trip.Participant;

namespace Trips.Application.Participants.Queries.GetParticipantBudget;

public sealed record GetParticipantBudgetQuery(Guid TripId, Guid UserId) : IQuery<ParticipantBudgetSummary?>;
