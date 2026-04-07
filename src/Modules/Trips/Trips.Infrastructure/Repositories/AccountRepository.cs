using System.Data;
using Dapper;
using Dapper.Contrib.Extensions;
using Trips.Domain.Entities.User.Account;
using Trips.Domain.Repositories;

namespace Trips.Infrastructure.Repositories;

public class AccountRepository : IAccountRepository
{
	private readonly IDbConnection connection;
	private readonly IDbTransaction transaction;

	public AccountRepository(IDbConnection connection, IDbTransaction transaction = null)
	{
		this.connection = connection;
		this.transaction = transaction;
	}

	public async Task<Account> FindById(Guid id)
	{
		var sql = @"
			SELECT *
			FROM accounts a
			WHERE a.id = @id
		";

		var dao = await connection.QueryFirstOrDefaultAsync<AccountDao>(sql, new { id }, transaction).ConfigureAwait(false);

		if (dao is null)
			return null;

		return dao.Export();
	}

	public async Task<Account> FindByUserId(Guid userId)
	{
		var sql = @"
			SELECT *
			FROM accounts a
			WHERE a.user_id = @userId
		";

		var dao = await connection.QueryFirstOrDefaultAsync<AccountDao>(sql, new { userId }, transaction).ConfigureAwait(false);

		if (dao is null)
			return null;

		return dao.Export();
	}

	public async Task<Account> FindUniqueByEmail(string email)
	{
		var sql = @"
			SELECT *
			FROM accounts a
			WHERE a.email = @email
		";

		var dao = await connection.QuerySingleOrDefaultAsync<AccountDao>(sql, new { email }, transaction).ConfigureAwait(false);

		if (dao is null)
			return null;

		return dao.Export();
	}

	public async Task Insert(Account account)
	{
		var dao = AccountDao.FromEntity(account);

		await connection.InsertAsync(dao, transaction).ConfigureAwait(false);
	}

	public async Task Update(Account account)
	{
		var dao = AccountDao.FromEntity(account);

		await connection.UpdateAsync(dao, transaction).ConfigureAwait(false);
	}
}

[Table("accounts")]
public class AccountDao
{
	[ExplicitKey]
	public Guid id { get; set; }
	public Guid user_id { get; set; }
	public string email { get; set; }
	public string? password_hash { get; set; }
	public DateTime? email_verified_at { get; set; }
	public DateTime? password_changed_at { get; set; }
	public bool active { get; set; }
	public DateTime created_at { get; set; }
	public DateTime updated_at { get; set; }

	public AccountDao() { }

	public static AccountDao FromEntity(Account entity) => new()
	{
		id = entity.Id,
		user_id = entity.UserId,
		email = entity.Email,
		password_hash = entity.PasswordHash,
		email_verified_at = entity.EmailVerifiedAt,
		password_changed_at = entity.PasswordChangedAt,
		active = entity.Active,
		created_at = entity.CreatedAt,
		updated_at = entity.UpdatedAt,
	};

	public Account Export() => new(
		id,
		user_id,
		email,
		password_hash,
		email_verified_at,
		password_changed_at,
		active,
		created_at,
		updated_at
	);
}
