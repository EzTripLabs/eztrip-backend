using Trips.Domain.Entities.Trip.Expense;

namespace EzTrip.Api.Dtos.Expenses;

public record ExpenseDto(
	Guid Id,
	Guid TripId,
	Guid? EventId,
	RelatedEventDto? RelatedEvent,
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
	bool IsPrivate
)
{
	public static ExpenseDto FromEntity(Expense entity)
	{
		var assignments = entity.Assignments
			.Select(a => new ExpenseAssignmentDto(a.UserId, a.OwedAmount))
			.ToList();

		var relatedEvent = entity.EventId.HasValue && entity.EventName is not null
			? new RelatedEventDto(entity.EventId.Value, entity.EventName)
			: null;

		return new ExpenseDto(
			entity.Id,
			entity.TripId,
			entity.EventId,
			relatedEvent,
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
			entity.IsPrivate
		);
	}
}
