using System;
using System.Collections.Generic;
using Trips.Application.Abstractions;
using Trips.Domain.Entities.Trip.Expense;

namespace Trips.Application.Expenses.Queries.GetExpenses;

public record GetExpensesQuery(Guid TripId) : IQuery<IEnumerable<Expense>>;
