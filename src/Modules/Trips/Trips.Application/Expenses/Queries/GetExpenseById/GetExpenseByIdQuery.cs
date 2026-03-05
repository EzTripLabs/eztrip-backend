using System;
using Trips.Application.Abstractions;
using Trips.Domain.Entities.Trip.Expense;

namespace Trips.Application.Expenses.Queries.GetExpenseById;

public record GetExpenseByIdQuery(Guid TripId, Guid ExpenseId) : IQuery<Expense?>;
