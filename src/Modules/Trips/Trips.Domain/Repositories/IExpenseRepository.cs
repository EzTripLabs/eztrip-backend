using Trips.Domain.Entities.Trip.Expense;

namespace Trips.Domain.Repositories;

public interface IExpenseRepository
{
	public Task<Expense?> FindById(Guid expenseId);

	public Task<IEnumerable<Expense>> FindAllByTripId(Guid tripId);

	public Task Insert(Expense expense);

	public Task Update(Expense expense);

	public Task Delete(Guid expenseId);
}
