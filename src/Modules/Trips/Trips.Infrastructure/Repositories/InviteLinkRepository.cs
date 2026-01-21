using System.Data;
using Dapper;
using Dapper.Contrib.Extensions;
using Trips.Domain.Entities.Trip.Invites;
using Trips.Domain.Repositories;

namespace Trips.Infrastructure.Repositories;

public class InviteLinkRepository : IInviteLinkRepository
{
	private readonly IDbConnection connection;
	private readonly IDbTransaction transaction;

	public InviteLinkRepository(IDbConnection connection, IDbTransaction transaction = null)
	{
		this.connection = connection;
		this.transaction = transaction;
	}

	public async Task Insert(InviteLink participant)
	{
		var dao = InviteLinkDao.FromEntitie(participant);

		await connection.InsertAsync(dao, transaction).ConfigureAwait(false);
	}

	public async Task Update(InviteLink participant)
	{
		var dao = InviteLinkDao.FromEntitie(participant);

		await connection.UpdateAsync(dao, transaction).ConfigureAwait(false);
	}

	public async Task<InviteLink> FindById(Guid inviteLinkId)
	{
		var sql = @"
			SELECT * FROM invite_links il WHERE il.id = @inviteLinkId
		";

		var result = await connection.QueryFirstOrDefaultAsync<InviteLinkDao>(
			sql,
			param: new { inviteLinkId },
			transaction
		).ConfigureAwait(false);

		return result?.Export();
	}

	public async Task<InviteLink> FindByTokenHash(string tokenHash)
	{
		var sql = @"
			SELECT * FROM invite_links il WHERE il.token_hash = @tokenHash
		";

		var result = await connection.QueryFirstOrDefaultAsync<InviteLinkDao>(
			sql,
			param: new { tokenHash },
			transaction
		).ConfigureAwait(false);

		return result?.Export();
	}

	public async Task<InviteLink> FindActiveByTripIdAndUserId(Guid tripId, Guid userId)
	{
		var sql = @"
			SELECT * FROM invite_links il
			WHERE
				il.trip_id = @tripId
				AND il.created_by = @userId
				AND il.revoked = FALSE
				AND il.expires_at > @now
		";

		var result = await connection.QueryFirstOrDefaultAsync<InviteLinkDao>(
			sql,
			param: new { tripId, userId, now = DateTime.UtcNow },
			transaction
		).ConfigureAwait(false);

		return result?.Export();
	}
}

[Table("invite_links")]
public class InviteLinkDao
{
	[ExplicitKey]
	public Guid id { get; private set; }
	public Guid trip_id { get; private set; }
	public string? token_hash { get; private set; }
	public DateTime expires_at { get; private set; }
	public bool revoked { get; private set; }
	public Guid created_by { get; private set; }
	public DateTime created_at { get; private set; }

	public InviteLinkDao() { }

	public static InviteLinkDao FromEntitie(InviteLink entitie) => new()
	{
		id = entitie.Id,
		trip_id = entitie.TripId,
		token_hash = entitie.TokenHash,
		expires_at = entitie.ExpiresAt,
		revoked = entitie.Revoked,
		created_by = entitie.CreatedBy,
		created_at = entitie.CreatedAt,
	};

	public InviteLink Export() => new(
		id,
		trip_id,
		token_hash,
		expires_at,
		revoked,
		created_by,
		created_at
	);
}
