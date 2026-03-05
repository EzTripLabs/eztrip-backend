using System;
using System.Collections.Generic;
using Trips.Application.Abstractions;

namespace Trips.Application.Expenses.Command.AddExpense
{
    public record AddExpenseCommand(
        Guid TripId,
        string Title,
        string? Description,
        string Category,
        decimal TotalAmount,
        string Currency,
        Guid PaidByUserId,
        List<Guid> ParticipantIds
    ) : ICommand<Result>;
}
