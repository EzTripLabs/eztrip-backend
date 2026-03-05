using System;
using System.Collections.Generic;
using System.Linq;

namespace EzTrip.Api.Dtos.Expenses;

public record ExpenseDto(
    Guid Id,
    Guid TripId,
    string Title,
    string Description,
    string Category,
    decimal TotalAmount,
    string Currency,
    Guid PaidByUserId,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    IEnumerable<ExpenseAssignmentDto> Assignments,
    int ParticipantsCount,
    decimal TotalOwed
);
