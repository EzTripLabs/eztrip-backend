using System.Data;
using Dapper;
using Dapper.Contrib.Extensions;
using Trips.Domain.Entities.Trip.Invitations;
using Trips.Domain.Repositories;

namespace Trips.Infrastructure.Repositories;

public class InvitationLinkRepository : IInvitationLinkRepository
{
	private readonly IDbConnection connection;
	private readonly IDbTransaction transaction;

	public InvitationLinkRepository(IDbConnection connection, IDbTransaction transaction = null)
	{
		this.connection = connection;
		this.transaction = transaction;
	}

	public async Task Insert(InvitationLink participant)
	{
		var dao = InvitationLinkDao.FromEntitie(participant);

		await connection.InsertAsync(dao, transaction).ConfigureAwait(false);
	}

	public async Task Update(InvitationLink participant)
	{
		var dao = InvitationLinkDao.FromEntitie(participant);

		await connection.UpdateAsync(dao, transaction).ConfigureAwait(false);
	}

	public async Task<InvitationLink> FindById(Guid invitationLinkId)
	{
		var sql = @"
			SELECT * FROM invitation_links il WHERE il.id = @invitationLinkId
		";

		var result = await connection.QueryFirstOrDefaultAsync<InvitationLinkDao>(
			sql,
			param: new { invitationLinkId },
			transaction
		).ConfigureAwait(false);

		return result?.Export();
	}

	public async Task<InvitationLink> FindByTokenHash(string tokenHash)
	{
		var sql = @"
			SELECT * FROM invitation_links il WHERE il.token_hash = @tokenHash
		";

		var result = await connection.QueryFirstOrDefaultAsync<InvitationLinkDao>(
			sql,
			param: new { tokenHash },
			transaction
		).ConfigureAwait(false);

		return result?.Export();
	}

	public async Task<InvitationLink> FindActiveByTripIdAndUserId(Guid tripId, Guid userId)
	{
		var sql = @"
			SELECT * FROM invitation_links il
			WHERE
				il.trip_id = @tripId
				AND il.created_by = @userId
				AND il.revoked = FALSE
				AND il.expires_at > @now
		";

		var result = await connection.QueryFirstOrDefaultAsync<InvitationLinkDao>(
			sql,
			param: new { tripId, userId, now = DateTime.UtcNow },
			transaction
		).ConfigureAwait(false);

		return result?.Export();
	}
}

[Table("invitation_links")]
public class InvitationLinkDao
{
	[ExplicitKey]
	public Guid id { get; private set; }
	public Guid trip_id { get; private set; }
	public string? token_hash { get; private set; }
	public DateTime expires_at { get; private set; }
	public bool revoked { get; private set; }
	public Guid created_by { get; private set; }
	public DateTime created_at { get; private set; }

	public InvitationLinkDao() { }

	public static InvitationLinkDao FromEntitie(InvitationLink entitie) => new()
	{
		id = entitie.Id,
		trip_id = entitie.TripId,
		token_hash = entitie.TokenHash,
		expires_at = entitie.ExpiresAt,
		revoked = entitie.Revoked,
		created_by = entitie.CreatedBy,
		created_at = entitie.CreatedAt,
	};

	public InvitationLink Export() => new(
		id,
		trip_id,
		token_hash,
		expires_at,
		revoked,
		created_by,
		created_at
	);
}
