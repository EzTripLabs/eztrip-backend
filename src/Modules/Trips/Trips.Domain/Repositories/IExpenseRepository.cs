using Trips.Domain.Entities.Trip.Expense;

namespace Trips.Domain.Repositories;

public interface IExpenseRepository
{
	public Task<Expense?> FindById(Guid expenseId);

	public Task<IEnumerable<Expense>> FindAllByTripId(Guid tripId, Guid requesterUserId);

	public Task<decimal> SumOwedAmountByUser(Guid tripId, Guid userId, string currency);

	public Task<IEnumerable<Expense>> FindByEventId(Guid eventId, Guid tripId, Guid requesterUserId);

	public Task Insert(Expense expense);

	public Task Update(Expense expense);

	public Task Delete(Guid expenseId);
}
