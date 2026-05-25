using Trips.Application.Abstractions;
using Trips.Domain.Entities.Trip.Expense;

namespace Trips.Application.Expenses.Queries.GetExpenses;

public record GetExpensesQuery(Guid TripId, Guid RequesterUserId) : IQuery<IEnumerable<Expense>>;
