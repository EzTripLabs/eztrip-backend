using Trips.Domain.Entities.Trip.Expense;

namespace Trips.Domain.Repositories;

public interface IExpenseRepository
{
	Task<Expense?> FindById(Guid expenseId);

	Task<IEnumerable<Expense>> FindAllByTripId(Guid tripId);

	Task Insert(Expense expense);

	Task Update(Expense expense);

	Task Delete(Guid expenseId);
}
