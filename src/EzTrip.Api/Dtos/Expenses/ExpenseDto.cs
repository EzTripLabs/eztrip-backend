using Trips.Domain.Entities.Trip.Expense;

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
)
{
	public static ExpenseDto FromEntity(Expense entity)
	{
		var assignments = entity.Assignments
			.Select(a => new ExpenseAssignmentDto(a.UserId, a.OwedAmount))
			.ToList();

		return new ExpenseDto(
			entity.Id,
			entity.TripId,
			entity.Title,
			entity.Description,
			entity.Category,
			entity.TotalAmount,
			entity.Currency,
			entity.PaidByUserId,
			entity.CreatedAt,
			entity.UpdatedAt,
			assignments,
			assignments.Count,
			assignments.Sum(a => a.OwedAmount)
		);
	}
}
