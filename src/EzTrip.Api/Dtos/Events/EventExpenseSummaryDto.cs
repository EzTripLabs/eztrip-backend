using Trips.Domain.Entities.Trip.Expense;

namespace EzTrip.Api.Dtos.Events;

public sealed record EventExpenseSummaryDto(
	Guid Id,
	string Title,
	string Category,
	decimal TotalAmount,
	string Currency,
	Guid PaidByUserId
)
{
	public static EventExpenseSummaryDto FromEntity(Expense entity) => new(
		Id: entity.Id,
		Title: entity.Title,
		Category: entity.Category,
		TotalAmount: entity.TotalAmount,
		Currency: entity.Currency,
		PaidByUserId: entity.PaidByUserId
	);
}
