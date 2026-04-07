using System.Data;
using Dapper;
using Dapper.Contrib.Extensions;
using Trips.Domain.Entities.User.ExternalIdentity;
using Trips.Domain.Repositories;

namespace Trips.Infrastructure.Repositories;

public class ExternalIdentityRepository : IExternalIdentityRepository
{
	private readonly IDbConnection connection;
	private readonly IDbTransaction? transaction;

	public ExternalIdentityRepository(IDbConnection connection, IDbTransaction? transaction = null)
	{
		this.connection = connection;
		this.transaction = transaction;
	}

	public async Task<ExternalIdentity?> FindByProviderAndSubject(string provider, string providerSubject)
	{
		var sql = @"
			SELECT *
			FROM external_identities ei
			WHERE
				ei.provider = @provider
				AND ei.provider_subject = @providerSubject
		";

		var dao = await connection.QuerySingleOrDefaultAsync<ExternalIdentityDao>(
			sql,
			new { provider, providerSubject },
			transaction
		).ConfigureAwait(false);

		return dao?.Export();
	}

	public async Task<ExternalIdentity?> FindByUserId(Guid userId)
	{
		var sql = @"
			SELECT *
			FROM external_identities ei
			WHERE ei.user_id = @userId
		";

		var dao = await connection.QuerySingleOrDefaultAsync<ExternalIdentityDao>(
			sql,
			new { userId },
			transaction
		).ConfigureAwait(false);

		return dao?.Export();
	}

	public async Task Insert(ExternalIdentity externalIdentity)
	{
		await connection.InsertAsync(ExternalIdentityDao.FromEntity(externalIdentity), transaction).ConfigureAwait(false);
	}
}

[Table("external_identities")]
public class ExternalIdentityDao
{
	[ExplicitKey]
	public Guid id { get; set; }
	public Guid user_id { get; set; }
	public string provider { get; set; }
	public string provider_subject { get; set; }
	public string email { get; set; }
	public DateTime created_at { get; set; }

	public static ExternalIdentityDao FromEntity(ExternalIdentity entity) => new()
	{
		id = entity.Id,
		user_id = entity.UserId,
		provider = entity.Provider,
		provider_subject = entity.ProviderSubject,
		email = entity.Email,
		created_at = entity.CreatedAt,
	};

	public ExternalIdentity Export() => new(id, user_id, provider, provider_subject, email, created_at);
}
