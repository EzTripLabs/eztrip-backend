using Trips.Domain.Primitives;

namespace Trips.Domain.Entities.Trip.Expense;

public class ExpenseAssignment : Entity
{
	public Guid Id { get; private set; }
	public Guid ExpenseId { get; private set; }
	public Guid UserId { get; private set; }
	public decimal OwedAmount { get; private set; }

	private ExpenseAssignment() { }

	public ExpenseAssignment(Guid id, Guid expenseId, Guid userId, decimal owedAmount)
	{
		Id = id;
		ExpenseId = expenseId;
		UserId = userId;
		OwedAmount = owedAmount;
	}

	public static ExpenseAssignment Create(Guid expenseId, Guid userId, decimal owedAmount)
	{
		return new ExpenseAssignment
		{
			Id = Guid.CreateVersion7(),
			ExpenseId = expenseId,
			UserId = userId,
			OwedAmount = owedAmount
		};
	}
}
