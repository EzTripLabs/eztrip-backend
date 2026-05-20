using System.Data;
using Dapper;
using Dapper.Contrib.Extensions;
using Trips.Domain.Entities.Trip.Invitation;
using Trips.Domain.Repositories;

namespace Trips.Infrastructure.Repositories;

public class EmailInvitationRepository : IEmailInvitationRepository
{
    private readonly IDbConnection connection;
    private readonly IDbTransaction transaction;

    public EmailInvitationRepository(IDbConnection connection, IDbTransaction transaction = null)
    {
        this.connection = connection;
        this.transaction = transaction;
    }

    public async Task Insert(EmailInvitation invitation)
    {
        var dao = TripEmailInvitationDao.FromEntity(invitation);

        await connection.InsertAsync(dao, transaction).ConfigureAwait(false);
    }

    public async Task Update(EmailInvitation invitation)
    {
        var dao = TripEmailInvitationDao.FromEntity(invitation);

        await connection.UpdateAsync(dao, transaction).ConfigureAwait(false);
    }

    public async Task<EmailInvitation?> FindByTokenHash(string tokenHash)
    {
        var sql = @"
            SELECT *
            FROM email_invitations
            WHERE token_hash = @tokenHash
        ";

        var dao = await connection
            .QuerySingleOrDefaultAsync<TripEmailInvitationDao>(sql, new { tokenHash }, transaction)
            .ConfigureAwait(false);

        return dao?.Export();
    }

    public async Task<EmailInvitation?> FindById(Guid id)
    {
        var sql = @"
            SELECT *
            FROM email_invitations
            WHERE id = @id
        ";

        var dao = await connection
            .QuerySingleOrDefaultAsync<TripEmailInvitationDao>(sql, new { id }, transaction)
            .ConfigureAwait(false);

        return dao?.Export();
    }

    public async Task<EmailInvitation?> FindPendingByEmailAndTrip(string email, Guid tripId)
    {
        var sql = @"
            SELECT *
            FROM email_invitations
            WHERE email = @email
              AND trip_id = @tripId
              AND accepted_at IS NULL
              AND revoked_at IS NULL
              AND expires_at > NOW() AT TIME ZONE 'UTC'
        ";

        var dao = await connection
            .QuerySingleOrDefaultAsync<TripEmailInvitationDao>(sql, new { email, tripId }, transaction)
            .ConfigureAwait(false);

        return dao?.Export();
    }

    public async Task<IReadOnlyList<EmailInvitation>> FindPendingByTripId(Guid tripId)
    {
        var sql = @"
            SELECT *
            FROM email_invitations
            WHERE trip_id = @tripId
              AND accepted_at IS NULL
              AND revoked_at IS NULL
              AND expires_at > NOW() AT TIME ZONE 'UTC'
        ";

        var daos = await connection
            .QueryAsync<TripEmailInvitationDao>(sql, new { tripId }, transaction)
            .ConfigureAwait(false);

        return daos.Select(d => d.Export()).ToList().AsReadOnly();
    }

    public async Task<int> CountPendingByEmailAndTrip(string email, Guid tripId)
    {
        var sql = @"
            SELECT COUNT(*)
            FROM email_invitations
            WHERE email = @email
              AND trip_id = @tripId
              AND accepted_at IS NULL
              AND revoked_at IS NULL
              AND expires_at > NOW() AT TIME ZONE 'UTC'
        ";

        return await connection
            .ExecuteScalarAsync<int>(sql, new { email, tripId }, transaction)
            .ConfigureAwait(false);
    }
}

[Table("email_invitations")]
public class TripEmailInvitationDao
{
    [ExplicitKey]
    public Guid id { get; set; }
    public Guid trip_id { get; set; }
    public Guid inviter_id { get; set; }
    public string email { get; set; }
    public string token_hash { get; set; }
    public DateTime? accepted_at { get; set; }
    public DateTime? revoked_at { get; set; }
    public DateTime expires_at { get; set; }
    public DateTime created_at { get; set; }

    public TripEmailInvitationDao() { }

    public static TripEmailInvitationDao FromEntity(EmailInvitation entity) => new()
    {
        id = entity.Id,
        trip_id = entity.TripId,
        inviter_id = entity.InviterId,
        email = entity.Email,
        token_hash = entity.TokenHash,
        accepted_at = entity.AcceptedAt,
        revoked_at = entity.RevokedAt,
        expires_at = entity.ExpiresAt,
        created_at = entity.CreatedAt,
    };

    public EmailInvitation Export() => new(
        id,
        trip_id,
        inviter_id,
        email,
        token_hash,
        accepted_at,
        revoked_at,
        expires_at,
        created_at
    );
}
