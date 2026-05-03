using Trips.Domain.Primitives;

namespace Trips.Domain.Events.Trip.Expense;

public record ExpenseUpdatedDomainEvent(Guid ExpenseId, Guid TripId) : IDomainEvent;
