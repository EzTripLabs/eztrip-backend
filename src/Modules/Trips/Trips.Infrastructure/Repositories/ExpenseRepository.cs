using System.Data;
using Dapper;
using Dapper.Contrib.Extensions;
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

	public async Task Insert(Expense expense)
	{
		var dao = ExpenseDao.FromEntity(expense);

		await connection.InsertAsync(dao, transaction).ConfigureAwait(false);

		if (expense.Assignments?.Count > 0)
		{
			var assignmentDaos = expense.Assignments.Select(ExpenseAssignmentDao.FromEntity).ToList();

			await connection.InsertAsync(assignmentDaos, transaction).ConfigureAwait(false);
		}
	}

	public async Task<Expense?> FindById(Guid expenseId)
	{
		var sql = @"
			SELECT e.*, ev.name AS event_name
			FROM expenses e
			LEFT JOIN events ev ON ev.id = e.event_id
			WHERE e.id = @expenseId
		";

		var dao = await connection.QueryFirstOrDefaultAsync<ExpenseDao>(sql, new { expenseId }, transaction).ConfigureAwait(false);

		if (dao is null)
			return null;

		var expense = dao.Export();

		var assignmentsSql = "SELECT * FROM expense_assignments WHERE expense_id = @expenseId";

		var assignments = await connection.QueryAsync<ExpenseAssignmentDao>(assignmentsSql, new { expenseId }, transaction).ConfigureAwait(false);

		expense.Assignments.AddRange(assignments.Select(a => a.Export()));

		return expense;
	}

	public Task Delete(Guid expenseId)
	{
		var sql = "DELETE FROM expenses WHERE id = @expenseId";
		return connection.ExecuteAsync(sql, new { expenseId }, transaction);
	}

	public async Task<IEnumerable<Expense>> FindAllByTripId(Guid tripId, Guid requesterUserId)
	{
		var sqlExpenses = @"
			SELECT e.*, ev.name AS event_name
			FROM expenses e
			LEFT JOIN events ev ON ev.id = e.event_id
			WHERE e.trip_id = @tripId
			  AND (
				e.is_private = false
				OR e.paid_by_user_id = @requesterUserId
				OR EXISTS (
					SELECT 1 FROM expense_assignments ea
					WHERE ea.expense_id = e.id AND ea.user_id = @requesterUserId
				)
			  )
		";

		var expenseDaos = (await connection.QueryAsync<ExpenseDao>(sqlExpenses, new { tripId, requesterUserId }, transaction).ConfigureAwait(false)).AsList();

		if (expenseDaos.Count == 0)
			return [];

		var expenseIds = expenseDaos.Select(e => e.id).ToArray();

		var sqlAssignments = @"
			SELECT * FROM expense_assignments WHERE expense_id = ANY(@expenseIds)
		";

		var assignmentDaos = await connection.QueryAsync<ExpenseAssignmentDao>(sqlAssignments, new { expenseIds }, transaction).ConfigureAwait(false);

		var assignmentsByExpense = assignmentDaos.GroupBy(a => a.expense_id).ToDictionary(g => g.Key, g => g.ToList());

		return expenseDaos.Select(dao =>
		{
			var expense = dao.Export();

			if (assignmentsByExpense.TryGetValue(dao.id, out var expenseAssignments))
				expense.Assignments.AddRange(expenseAssignments.Select(a => a.Export()));

			return expense;
		});
	}

	public async Task<decimal> SumOwedAmountByUser(Guid tripId, Guid userId, string currency)
	{
		var sql = @"
			SELECT COALESCE(SUM(ea.owed_amount), 0)
			FROM expense_assignments ea
			INNER JOIN expenses e ON e.id = ea.expense_id
			WHERE e.trip_id = @tripId
			  AND ea.user_id = @userId
			  AND e.currency = @currency
		";

		return await connection.ExecuteScalarAsync<decimal>(
			sql,
			new { tripId, userId, currency },
			transaction
		).ConfigureAwait(false);
	}

	public async Task<IEnumerable<Expense>> FindByEventId(Guid eventId, Guid tripId, Guid requesterUserId)
	{
		// Mostra todos os gastos nao-privados do evento + os privados do proprio requester (pagador).
		// Diferente da listagem geral de gastos, aqui nao consideramos quem esta na divisao -
		// e um resumo do evento, visivel a qualquer participante da viagem.
		var sqlExpenses = @"
			SELECT e.*, ev.name AS event_name
			FROM expenses e
			LEFT JOIN events ev ON ev.id = e.event_id
			WHERE e.event_id = @eventId
			  AND e.trip_id = @tripId
			  AND (
				e.is_private = false
				OR e.paid_by_user_id = @requesterUserId
			  )
		";

		var expenseDaos = (await connection.QueryAsync<ExpenseDao>(sqlExpenses, new { eventId, tripId, requesterUserId }, transaction).ConfigureAwait(false)).AsList();

		if (expenseDaos.Count == 0)
			return [];

		var expenseIds = expenseDaos.Select(e => e.id).ToArray();

		var sqlAssignments = @"
			SELECT * FROM expense_assignments WHERE expense_id = ANY(@expenseIds)
		";

		var assignmentDaos = await connection.QueryAsync<ExpenseAssignmentDao>(sqlAssignments, new { expenseIds }, transaction).ConfigureAwait(false);

		var assignmentsByExpense = assignmentDaos.GroupBy(a => a.expense_id).ToDictionary(g => g.Key, g => g.ToList());

		return expenseDaos.Select(dao =>
		{
			var expense = dao.Export();

			if (assignmentsByExpense.TryGetValue(dao.id, out var expenseAssignments))
				expense.Assignments.AddRange(expenseAssignments.Select(a => a.Export()));

			return expense;
		});
	}

	public async Task Update(Expense expense)
	{
		var dao = ExpenseDao.FromEntity(expense);

		await connection.UpdateAsync(dao, transaction).ConfigureAwait(false);

		await connection.ExecuteAsync(
			"DELETE FROM expense_assignments WHERE expense_id = @expenseId",
			new { expenseId = expense.Id },
			transaction
		).ConfigureAwait(false);

		if (expense.Assignments?.Count > 0)
		{
			var assignmentDaos = expense.Assignments.Select(ExpenseAssignmentDao.FromEntity).ToList();

			await connection.InsertAsync(assignmentDaos, transaction).ConfigureAwait(false);
		}
	}
}

[Table("expenses")]
public class ExpenseDao
{
	[ExplicitKey]
	public Guid id { get; set; }
	public Guid trip_id { get; set; }
	public Guid? event_id { get; set; }
	[Computed]
	public string? event_name { get; set; }
	public string title { get; set; }
	public string description { get; set; }
	public string category { get; set; }
	public decimal total_amount { get; set; }
	public string currency { get; set; }
	public Guid paid_by_user_id { get; set; }
	public DateTime created_at { get; set; }
	public DateTime updated_at { get; set; }
	public bool is_private { get; set; }

	public ExpenseDao() { }

	public static ExpenseDao FromEntity(Expense entity) => new()
	{
		id = entity.Id,
		trip_id = entity.TripId,
		event_id = entity.EventId,
		title = entity.Title,
		description = entity.Description,
		category = entity.Category,
		total_amount = entity.TotalAmount,
		currency = entity.Currency,
		paid_by_user_id = entity.PaidByUserId,
		created_at = entity.CreatedAt,
		updated_at = entity.UpdatedAt,
		is_private = entity.IsPrivate,
	};

	public Expense Export() => new(
		id,
		trip_id,
		event_id,
		title,
		description,
		category,
		total_amount,
		currency,
		paid_by_user_id,
		created_at,
		updated_at,
		is_private,
		event_name
	);
}

[Table("expense_assignments")]
public class ExpenseAssignmentDao
{
	[ExplicitKey]
	public Guid id { get; set; }
	public Guid expense_id { get; set; }
	public Guid user_id { get; set; }
	public decimal owed_amount { get; set; }

	public ExpenseAssignmentDao() { }

	public static ExpenseAssignmentDao FromEntity(ExpenseAssignment entity) => new()
	{
		id = entity.Id,
		expense_id = entity.ExpenseId,
		user_id = entity.UserId,
		owed_amount = entity.OwedAmount,
	};

	public ExpenseAssignment Export() => new(
		id,
		expense_id,
		user_id,
		owed_amount
	);
}
