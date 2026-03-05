using Trips.Domain.Entities.Trip.Expense;

namespace Trips.Domain.Repositories
{
    public interface IExpenseRepository
    {
        Task<Expense?> FindById(Guid expenseId);

        Task<IEnumerable<Expense>> GetExpensesByTripId(Guid tripId);

        Task Add(Expense expense);

        Task UpdateExpense(Expense expense);

        Task DeleteExpense(Guid expenseId);
    }
}
