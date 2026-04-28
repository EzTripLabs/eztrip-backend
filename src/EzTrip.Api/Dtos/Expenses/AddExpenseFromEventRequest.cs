namespace EzTrip.Api.Dtos.Expenses;

public record AddExpenseFromEventRequest(
	Guid EventId,
	string? Title,
	string? Description,
	string Category,
	decimal TotalAmount,
	string Currency
);
