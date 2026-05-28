namespace EzTrip.Api.Dtos.Expenses;

public record AddExpenseRequest(
	string Title,
	string Description,
	string Category,
	decimal TotalAmount,
	string Currency,
	IEnumerable<Guid> ParticipantIds,
	bool IsPrivate,
	Guid? EventId
);
