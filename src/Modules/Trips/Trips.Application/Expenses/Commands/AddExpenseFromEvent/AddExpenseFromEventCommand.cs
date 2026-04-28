using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;

namespace Trips.Application.Expenses.Commands.AddExpenseFromEvent;

public record AddExpenseFromEventCommand(
	Guid TripId,
	Guid EventId,
	string? Title,
	string? Description,
	string Category,
	decimal TotalAmount,
	string Currency,
	Guid PaidByUserId
) : ICommand<Result<Guid>>;
