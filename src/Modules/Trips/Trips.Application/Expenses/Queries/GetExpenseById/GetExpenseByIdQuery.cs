using Trips.Application.Abstractions;
using Trips.Domain.Entities.Trip.Expense;

namespace Trips.Application.Expenses.Queries.GetExpenseById;

public record GetExpenseByIdQuery(Guid TripId, Guid ExpenseId, Guid RequesterUserId) : IQuery<Expense?>;
