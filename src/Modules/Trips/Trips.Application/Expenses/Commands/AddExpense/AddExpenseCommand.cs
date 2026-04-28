using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;

namespace Trips.Application.Expenses.Commands.AddExpense;

public record AddExpenseCommand(
	Guid TripId,
	string Title,
	string? Description,
	string Category,
	decimal TotalAmount,
	string Currency,
	Guid PaidByUserId,
	List<Guid> ParticipantIds,
	Guid? EventId = null
) : ICommand<Result<Guid>>;
