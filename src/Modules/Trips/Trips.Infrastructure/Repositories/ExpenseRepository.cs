using System.Data;
using Dapper;
using Trips.Domain.Entities.Trip.Expense;
using Trips.Domain.Repositories;

namespace Trips.Infrastructure.Repositories;

public class ExpenseRepository : IExpenseRepository
{
    private readonly IDbConnection connection;
    private readonly IDbTransaction transaction;

    public ExpenseRepository(IDbConnection connection, IDbTransaction transaction = null)
    {
        this.connection = connection;
        this.transaction = transaction;
    }

    public async Task Add(Expense expense)
    {
        var sqlExpense = @"
            INSERT INTO expenses (id, trip_id, title, description, category, total_amount, currency, paid_by_user_id, created_at, updated_at)
            VALUES (@Id, @TripId, @Title, @Description, @Category, @TotalAmount, @Currency, @PaidByUserId, @CreatedAt, @UpdatedAt)
        ";

        await connection.ExecuteAsync(sqlExpense, param: expense, transaction: transaction).ConfigureAwait(false);

        if (expense.Assignments?.Count > 0)
        {
            var sqlAssignment = @"
                INSERT INTO expense_assignments (id, expense_id, user_id, owed_amount)
                VALUES (@Id, @ExpenseId, @UserId, @OwedAmount)
            ";

            foreach (var a in expense.Assignments)
            {
                await connection.ExecuteAsync(sqlAssignment, param: new
                {
                    Id = a.Id,
                    ExpenseId = a.ExpenseId,
                    UserId = a.UserId,
                    OwedAmount = a.OwedAmount
                }, transaction: transaction).ConfigureAwait(false);
            }
        }
    }

    public Task DeleteExpense(Guid expenseId)
    {
        var sql = "DELETE FROM expenses WHERE id = @expenseId";
        return connection.ExecuteAsync(sql, new { expenseId }, transaction: transaction);
    }

    public Task<IEnumerable<Expense>> GetExpensesByTripId(Guid tripId)
    {
        // simple implementation: load basic expense fields, not assignments
        var sql = @"
            SELECT id, trip_id as TripId, title, description, category, total_amount as TotalAmount, currency, paid_by_user_id as PaidByUserId, created_at as CreatedAt, updated_at as UpdatedAt
            FROM expenses
            WHERE trip_id = @tripId
        ";

        return connection.QueryAsync<Expense>(sql, new { tripId }, transaction: transaction);
    }

    public Task UpdateExpense(Expense expense)
    {
        var sql = @"
            UPDATE expenses SET
                title = @Title,
                description = @Description,
                category = @Category,
                total_amount = @TotalAmount,
                currency = @Currency,
                paid_by_user_id = @PaidByUserId,
                updated_at = @UpdatedAt
            WHERE id = @Id
        ";

        return connection.ExecuteAsync(sql, param: expense, transaction: transaction);
    }
}
