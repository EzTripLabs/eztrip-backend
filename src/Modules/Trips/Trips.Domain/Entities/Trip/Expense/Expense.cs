using Trips.Domain.Events.Trip.Expense;
using Trips.Domain.Primitives;
using System.Linq;

namespace Trips.Domain.Entities.Trip.Expense;

public class Expense : Entity
{
	public Guid Id { get; private set; }
	public Guid TripId { get; private set; }
	public Guid? EventId { get; private set; }
	public string? EventName { get; private set; }
	public string Title { get; private set; }
	public string Description { get; private set; }
	public string Category { get; private set; }
	public decimal TotalAmount { get; private set; }
	public string Currency { get; private set; }
	public Guid PaidByUserId { get; private set; }
	public DateTime CreatedAt { get; private set; }
	public DateTime UpdatedAt { get; private set; }
	public bool IsPrivate { get; private set; }

	public List<ExpenseAssignment> Assignments { get; private set; } = new();

	private Expense() { }

	public Expense(
		Guid id,
		Guid tripId,
		Guid? eventId,
		string title,
		string description,
		string category,
		decimal totalAmount,
		string currency,
		Guid paidByUserId,
		DateTime createdAt,
		DateTime updatedAt,
		bool isPrivate,
		string? eventName = null
	)
	{
		Id = id;
		TripId = tripId;
		EventId = eventId;
		EventName = eventName;
		Title = title;
		Description = description;
		Category = category;
		TotalAmount = totalAmount;
		Currency = currency;
		PaidByUserId = paidByUserId;
		CreatedAt = createdAt;
		UpdatedAt = updatedAt;
		IsPrivate = isPrivate;
	}

	public static Expense Create(
		Guid tripId,
		string title,
		string? description,
		string category,
		decimal totalAmount,
		string currency,
		Guid paidByUserId,
		List<Guid> participantIds,
		bool isPrivate,
		Guid? eventId = null
	)
	{
		var expense = new Expense
		{
			Id = Guid.CreateVersion7(),
			TripId = tripId,
			EventId = eventId,
			Title = title,
			Description = description ?? string.Empty,
			Category = category,
			TotalAmount = totalAmount,
			Currency = currency,
			PaidByUserId = paidByUserId,
			CreatedAt = DateTime.UtcNow,
			UpdatedAt = DateTime.UtcNow,
			IsPrivate = isPrivate,
		};

		expense.Assignments.AddRange(CalculateAssignments(expense.Id, totalAmount, paidByUserId, participantIds));

		expense.RaiseDomainEvent(new ExpenseCreatedDomainEvent(expense.Id, expense.TripId));

		return expense;
	}

	public void Update(
		string title,
		string? description,
		string category,
		decimal totalAmount,
		string currency,
		Guid paidByUserId,
		List<Guid> participantIds,
		bool isPrivate,
		Guid? eventId = null
	)
	{
		Title = title;
		Description = description ?? string.Empty;
		Category = category;
		TotalAmount = totalAmount;
		Currency = currency;
		PaidByUserId = paidByUserId;
		EventId = eventId;
		IsPrivate = isPrivate;
		UpdatedAt = DateTime.UtcNow;

		Assignments.Clear();
		Assignments.AddRange(CalculateAssignments(Id, totalAmount, paidByUserId, participantIds));

		RaiseDomainEvent(new ExpenseUpdatedDomainEvent(Id, TripId));
	}

	public IEnumerable<Guid> GetInvolvedUserIds()
	{
		return Assignments
			.Select(a => a.UserId)
			.Append(PaidByUserId)
			.Distinct();
	}

	private static List<ExpenseAssignment> CalculateAssignments(Guid expenseId, decimal totalAmount, Guid paidByUserId, List<Guid> participantIds)
	{
		if (participantIds is null || participantIds.Count == 0)
			return [];

		var count = participantIds.Count;
		var share = decimal.Round(decimal.Divide(totalAmount, (decimal)count), 2);
		var remainder = decimal.Subtract(totalAmount, decimal.Multiply(share, (decimal)count));

		var remainderRecipient = participantIds.Contains(paidByUserId)
			? paidByUserId
			: participantIds[0];

		return participantIds
			.Select(userId =>
			{
				var owed = userId == remainderRecipient ? decimal.Add(share, remainder) : share;
				return ExpenseAssignment.Create(expenseId, userId, owed);
			})
			.ToList();
	}
}
