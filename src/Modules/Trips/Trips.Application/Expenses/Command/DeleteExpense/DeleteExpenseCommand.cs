using System;
using Trips.Application.Abstractions;

namespace Trips.Application.Expenses.Command.DeleteExpense;

public record DeleteExpenseCommand(
    Guid TripId,
    Guid ExpenseId
) : ICommand<Result>;
