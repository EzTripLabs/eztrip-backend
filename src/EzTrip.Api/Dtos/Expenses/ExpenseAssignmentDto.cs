using System;

namespace EzTrip.Api.Dtos.Expenses;

public record ExpenseAssignmentDto(
    Guid UserId,
    decimal OwedAmount
);
