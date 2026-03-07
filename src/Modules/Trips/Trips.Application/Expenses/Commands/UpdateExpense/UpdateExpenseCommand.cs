using Trips.Application.Abstractions;

namespace Trips.Application.Expenses.Commands.UpdateExpense;

public record UpdateExpenseCommand(
	Guid TripId,
	Guid ExpenseId,
	string Title,
	string? Description,
	string Category,
	decimal TotalAmount,
	string Currency,
	Guid PaidByUserId,
	List<Guid> ParticipantIds
) : ICommand<Result>;
