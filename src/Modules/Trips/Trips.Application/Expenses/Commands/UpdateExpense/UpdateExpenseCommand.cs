using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;

namespace Trips.Application.Expenses.Commands.UpdateExpense;

public record UpdateExpenseCommand(
	Guid TripId,
	Guid ExpenseId,
	Guid RequesterUserId,
	string Title,
	string? Description,
	string Category,
	decimal TotalAmount,
	string Currency,
	List<Guid> ParticipantIds,
	bool IsPrivate,
	Guid? EventId
) : ICommand<Result>;
