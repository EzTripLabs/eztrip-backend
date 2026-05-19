using Trips.Domain.Primitives;

namespace Trips.Domain.Events.Trip.Expense;

public record ExpenseDeletedDomainEvent(Guid ExpenseId, Guid TripId) : IDomainEvent;
