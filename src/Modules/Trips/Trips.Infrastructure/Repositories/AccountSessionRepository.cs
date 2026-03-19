using System.Data;
using Dapper;
using Dapper.Contrib.Extensions;
using Trips.Domain.Entities.User.Account;
using Trips.Domain.Repositories;

namespace Trips.Infrastructure.Repositories;

public class AccountSessionRepository : IAccountSessionRepository
{
	private readonly IDbConnection connection;
	private readonly IDbTransaction? transaction;

	public AccountSessionRepository(IDbConnection connection, IDbTransaction? transaction = null)
	{
		this.connection = connection;
		this.transaction = transaction;
	}

	public async Task<AccountSession?> FindAvailableByRefreshTokenHash(string refreshTokenHash)
	{
		var sql = @"
			SELECT
				s.id,
				s.account_id,
				s.refresh_token_hash,
				s.expires_at,
				s.revoked_at,
				s.created_at,
				s.updated_at
			FROM
				account_sessions s
			WHERE
				s.refresh_token_hash = @refreshTokenHash
				AND s.revoked_at IS NULL
		";

		var dao = await connection.QuerySingleOrDefaultAsync<AccountSessionDao>(
			sql,
			new { refreshTokenHash },
			transaction
		).ConfigureAwait(false);

		return dao?.Export();
	}

	public async Task Insert(AccountSession session)
	{
		await connection.InsertAsync(AccountSessionDao.FromEntity(session), transaction).ConfigureAwait(false);
	}

	public async Task Update(AccountSession session)
	{
		await connection.UpdateAsync(AccountSessionDao.FromEntity(session), transaction).ConfigureAwait(false);
	}

	public async Task RevokeAllByAccountId(Guid accountId)
	{
		var sql = @"
			UPDATE
				account_sessions
			SET
				revoked_at = @now,
				updated_at = @now
			WHERE
				account_id = @accountId
				AND revoked_at IS NULL
		";

		await connection.ExecuteAsync(sql, new { accountId, now = DateTime.UtcNow }, transaction).ConfigureAwait(false);
	}
}

[Table("account_sessions")]
public class AccountSessionDao
{
	[ExplicitKey]
	public Guid id { get; set; }
	public Guid account_id { get; set; }
	public string refresh_token_hash { get; set; } = string.Empty;
	public DateTime expires_at { get; set; }
	public DateTime? revoked_at { get; set; }
	public DateTime created_at { get; set; }
	public DateTime updated_at { get; set; }

	public static AccountSessionDao FromEntity(AccountSession entity) => new()
	{
		id = entity.Id,
		account_id = entity.AccountId,
		refresh_token_hash = entity.RefreshTokenHash,
		expires_at = entity.ExpiresAt,
		revoked_at = entity.RevokedAt,
		created_at = entity.CreatedAt,
		updated_at = entity.UpdatedAt,
	};

	public AccountSession Export() => new(
		id,
		account_id,
		refresh_token_hash,
		expires_at,
		revoked_at,
		created_at,
		updated_at
	);
}
