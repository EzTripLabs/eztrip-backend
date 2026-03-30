using System.Data;
using Dapper;
using Dapper.Contrib.Extensions;
using Trips.Domain.Entities.User.Account;
using Trips.Domain.Repositories;

namespace Trips.Infrastructure.Repositories;

public class AccountActionTokenRepository : IAccountActionTokenRepository
{
	private readonly IDbConnection connection;
	private readonly IDbTransaction? transaction;

	public AccountActionTokenRepository(IDbConnection connection, IDbTransaction? transaction = null)
	{
		this.connection = connection;
		this.transaction = transaction;
	}

	public async Task<AccountActionToken?> FindAvailableByTokenHash(string tokenHash, string type)
	{
		var sql = @"
			SELECT
				t.id,
				t.account_id,
				t.token_hash,
				t.type,
				t.expires_at,
				t.used_at,
				t.revoked_at,
				t.created_at,
				t.updated_at
			FROM
				account_action_tokens t
			WHERE
				t.token_hash = @tokenHash
				AND t.type = @type
				AND t.used_at IS NULL
				AND t.revoked_at IS NULL
		";

		var dao = await connection.QuerySingleOrDefaultAsync<AccountActionTokenDao>(
			sql,
			new { tokenHash, type },
			transaction
		).ConfigureAwait(false);

		return dao?.Export();
	}

	public async Task Insert(AccountActionToken token)
	{
		await connection.InsertAsync(AccountActionTokenDao.FromEntity(token), transaction).ConfigureAwait(false);
	}

	public async Task Update(AccountActionToken token)
	{
		await connection.UpdateAsync(AccountActionTokenDao.FromEntity(token), transaction).ConfigureAwait(false);
	}

	public async Task RevokePendingTokens(Guid accountId, string type)
	{
		var sql = @"
			UPDATE account_action_tokens
			SET
				revoked_at = @now,
				updated_at = @now
			WHERE
				account_id = @accountId
				AND type = @type
				AND used_at IS NULL
				AND revoked_at IS NULL
		";

		await connection.ExecuteAsync(sql, new { accountId, type, now = DateTime.UtcNow }, transaction).ConfigureAwait(false);
	}
}

[Table("account_action_tokens")]
public class AccountActionTokenDao
{
	[ExplicitKey]
	public Guid id { get; set; }
	public Guid account_id { get; set; }
	public string token_hash { get; set; } = string.Empty;
	public string type { get; set; } = string.Empty;
	public DateTime expires_at { get; set; }
	public DateTime? used_at { get; set; }
	public DateTime? revoked_at { get; set; }
	public DateTime created_at { get; set; }
	public DateTime updated_at { get; set; }

	public static AccountActionTokenDao FromEntity(AccountActionToken entity) => new()
	{
		id = entity.Id,
		account_id = entity.AccountId,
		token_hash = entity.TokenHash,
		type = entity.Type,
		expires_at = entity.ExpiresAt,
		used_at = entity.UsedAt,
		revoked_at = entity.RevokedAt,
		created_at = entity.CreatedAt,
		updated_at = entity.UpdatedAt,
	};

	public AccountActionToken Export() => new(
		id,
		account_id,
		token_hash,
		type,
		expires_at,
		used_at,
		revoked_at,
		created_at,
		updated_at
	);
}
