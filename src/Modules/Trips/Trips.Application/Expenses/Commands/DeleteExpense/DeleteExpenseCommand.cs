using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;

namespace Trips.Application.Expenses.Commands.DeleteExpense;

public record DeleteExpenseCommand(
	Guid TripId,
	Guid ExpenseId,
	Guid RequesterUserId
) : ICommand<Result>;
