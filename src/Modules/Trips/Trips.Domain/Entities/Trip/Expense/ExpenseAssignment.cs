public class ExpenseAssignment
{
	public Guid Id { get; private set; }
	public Guid ExpenseId { get; private set; }
	public Guid UserId { get; private set; }
	public decimal OwedAmount { get; private set; }

	public ExpenseAssignment() { }

	public static ExpenseAssignment Create(Guid expenseId, Guid userId, decimal owedAmount)
	{
		return new ExpenseAssignment
		{
			Id = Guid.NewGuid(),
			ExpenseId = expenseId,
			UserId = userId,
			OwedAmount = owedAmount
		};
	}
}
