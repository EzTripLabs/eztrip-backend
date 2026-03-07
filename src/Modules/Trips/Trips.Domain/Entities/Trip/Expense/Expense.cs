using Trips.Domain.Primitives;

namespace Trips.Domain.Entities.Trip.Expense;

public class Expense : Entity
{
	public Guid Id { get; private set; }
	public Guid TripId { get; private set; }
	public string Title { get; private set; }
	public string Description { get; private set; }
	public string Category { get; private set; }
	public decimal TotalAmount { get; private set; }
	public string Currency { get; private set; }
	public Guid PaidByUserId { get; private set; }
	public DateTime CreatedAt { get; private set; }
	public DateTime UpdatedAt { get; private set; }

	public List<ExpenseAssignment> Assignments { get; private set; } = new();

	private Expense() { }

	public Expense(
		Guid id,
		Guid tripId,
		string title,
		string description,
		string category,
		decimal totalAmount,
		string currency,
		Guid paidByUserId,
		DateTime createdAt,
		DateTime updatedAt
	)
	{
		Id = id;
		TripId = tripId;
		Title = title;
		Description = description;
		Category = category;
		TotalAmount = totalAmount;
		Currency = currency;
		PaidByUserId = paidByUserId;
		CreatedAt = createdAt;
		UpdatedAt = updatedAt;
	}

	public static Expense Create(
		Guid tripId,
		string title,
		string? description,
		string category,
		decimal totalAmount,
		string currency,
		Guid paidByUserId,
		List<Guid> participantIds
	)
	{
		var expense = new Expense
		{
			Id = Guid.CreateVersion7(),
			TripId = tripId,
			Title = title,
			Description = description ?? string.Empty,
			Category = category,
			TotalAmount = totalAmount,
			Currency = currency,
			PaidByUserId = paidByUserId,
			CreatedAt = DateTime.UtcNow,
			UpdatedAt = DateTime.UtcNow,
		};

		if (participantIds is null || participantIds.Count == 0)
			return expense;

		var count = participantIds.Count;
		var share = Math.Round(totalAmount / count, 2);
		var remainder = totalAmount - share * count;

		var remainderRecipient = participantIds.Contains(paidByUserId)
			? paidByUserId
			: participantIds[0];

		foreach (var userId in participantIds)
		{
			var owed = userId == remainderRecipient ? share + remainder : share;
			expense.Assignments.Add(ExpenseAssignment.Create(expense.Id, userId, owed));
		}

		return expense;
	}

	public void Update(
		string title,
		string? description,
		string category,
		decimal totalAmount,
		string currency,
		Guid paidByUserId,
		List<Guid> participantIds
	)
	{
		Title = title;
		Description = description ?? string.Empty;
		Category = category;
		TotalAmount = totalAmount;
		Currency = currency;
		PaidByUserId = paidByUserId;
		UpdatedAt = DateTime.UtcNow;

		Assignments.Clear();

		if (participantIds is null || participantIds.Count == 0)
			return;

		var count = participantIds.Count;
		var share = Math.Round(totalAmount / count, 2);
		var remainder = totalAmount - share * count;

		var remainderRecipient = participantIds.Contains(paidByUserId)
			? paidByUserId
			: participantIds[0];

		foreach (var userId in participantIds)
		{
			var owed = userId == remainderRecipient ? share + remainder : share;
			Assignments.Add(ExpenseAssignment.Create(Id, userId, owed));
		}
	}
}
