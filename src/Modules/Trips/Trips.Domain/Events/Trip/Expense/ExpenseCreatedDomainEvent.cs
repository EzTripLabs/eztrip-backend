using Trips.Domain.Primitives;

namespace Trips.Domain.Events.Trip.Expense;

public record ExpenseCreatedDomainEvent(Guid ExpenseId, Guid TripId) : IDomainEvent;
