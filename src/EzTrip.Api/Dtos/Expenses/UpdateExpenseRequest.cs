namespace EzTrip.Api.Dtos.Expenses;

public record UpdateExpenseRequest(
	string Title,
	string Description,
	string Category,
	decimal TotalAmount,
	string Currency,
	Guid PaidByUserId,
	List<Guid> ParticipantIds
);
