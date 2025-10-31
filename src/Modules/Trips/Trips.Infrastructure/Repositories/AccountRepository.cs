using System.Data;
using Dapper;
using Dapper.Contrib.Extensions;
using Trips.Domain.Entities.Account;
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
			SELECT
				a.id,
				a.user_id,
				a.email,
				a.password_hash,
				a.refresh_token,
				a.refresh_token_expires_at,
				a.active,
				a.created_at,
				a.updated_at
			FROM accounts a
			WHERE a.id = @id
		";

		var dao = await connection.QueryFirstOrDefaultAsync<AccountDao>(sql, new { id }, transaction).ConfigureAwait(false);

		if (dao is null)
			return null;

		return dao.Export();
	}

	public async Task<Account> FindUniqueByEmail(string email)
	{
		var sql = @"
			SELECT
				a.id,
				a.user_id,
				a.email,
				a.password_hash,
				a.refresh_token,
				a.refresh_token_expires_at,
				a.active,
				a.created_at,
				a.updated_at
			FROM accounts a
			WHERE a.email = @email
		";

		var dao = await connection.QuerySingleOrDefaultAsync<AccountDao>(sql, new { email }, transaction).ConfigureAwait(false);

		if (dao is null)
			return null;

		return dao.Export();
	}

	public async Task<Account> FindUniqueByRefreshToken(string refreshToken)
	{
		var sql = @"
			SELECT
				a.id,
				a.user_id,
				a.email,
				a.password_hash,
				a.refresh_token,
				a.refresh_token_expires_at,
				a.active,
				a.created_at,
				a.updated_at
			FROM accounts a
			WHERE a.refresh_token = @refreshToken
		";

		var dao = await connection.QuerySingleOrDefaultAsync<AccountDao>(sql, new { refreshToken }, transaction).ConfigureAwait(false);

		if (dao is null)
			return null;

		return dao.Export();
	}

	public async Task Insert(Account account)
	{
		var dao = AccountDao.FromEntitie(account);

		await connection.InsertAsync(dao, transaction).ConfigureAwait(false);
	}

	public async Task Update(Account account)
	{
		var dao = AccountDao.FromEntitie(account);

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
	public string password_hash { get; set; }
	public string refresh_token { get; set; }
	public DateTime? refresh_token_expires_at { get; set; }
	public bool active { get; set; }
	public DateTime created_at { get; set; }
	public DateTime updated_at { get; set; }

	public AccountDao() { }

	public static AccountDao FromEntitie(Account entitie) => new()
	{
		id = entitie.Id,
		user_id = entitie.UserId,
		email = entitie.Email,
		password_hash = entitie.PasswordHash,
		refresh_token = entitie.RefreshToken,
		refresh_token_expires_at = entitie.RefreshTokenExpiresAt,
		active = entitie.Active,
		created_at = entitie.CreatedAt,
		updated_at = entitie.UpdatedAt,
	};

	public Account Export() => new(
		id,
		user_id,
		email,
		password_hash,
		refresh_token,
		refresh_token_expires_at,
		active,
		created_at,
		updated_at
	);
}
