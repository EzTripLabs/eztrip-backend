using System.Data;
using Dapper;
using Dapper.Contrib.Extensions;
using Trips.Domain.Aggregates.Trip.Participant;
using Trips.Domain.Entities.Trip.Participant;
using Trips.Domain.Entities.Trip.Permissions;
using Trips.Domain.Repositories;

namespace Trips.Infrastructure.Repositories;

public class ParticipantRepository : IParticipantRepository
{
	private readonly IDbConnection connection;
	private readonly IDbTransaction transaction;

	public ParticipantRepository(IDbConnection connection, IDbTransaction transaction = null)
	{
		this.connection = connection;
		this.transaction = transaction;
	}

	public async Task Insert(Participant participant)
	{
		var dao = ParticipantDao.FromEntitie(participant);

		await connection.InsertAsync(dao, transaction).ConfigureAwait(false);
	}

	public async Task Update(Participant participant)
	{
		var dao = ParticipantDao.FromEntitie(participant);

		await connection.InsertAsync(dao, transaction).ConfigureAwait(false);
	}

	public async Task<Participant> FindByTripIdAndUserId(Guid tripId, Guid userId)
	{
		var sql = @"
			SELECT * FROM participants p WHERE p.trip_id = @tripId AND p.user_id = @userId
		";

		var result = await connection.QueryFirstOrDefaultAsync<ParticipantDao>(
			sql,
			param: new { tripId, userId },
			transaction
		).ConfigureAwait(false);

		return result?.Export();
	}

	public async Task<IEnumerable<ParticipantSummary>> FindSummariesByTripsIds(IEnumerable<Guid> tripsIds)
	{
		var sql = @"
			SELECT
				p.trip_id,
				p.user_id,
				u.name,
				p.is_admin,
				u.avatar_path,
				u.avatar_color
			FROM participants p
			INNER JOIN users u ON p.user_id = u.id
			WHERE p.trip_id = ANY(@tripsIds)
		";

		var result = await connection.QueryAsync<ParticipantSummary>(
			sql,
			param: new { tripsIds = tripsIds.ToArray() },
			transaction
		).ConfigureAwait(false);

		return result;
	}

	#region Permissions

	public async Task UpsertPermissions(IEnumerable<ParticipantPermission> participantPermission)
	{
		var sql = @"
			INSERT INTO participant_permissions (trip_id, user_id, module, value)
			VALUES (@TripId, @UserId, @Module, @Value)
			ON CONFLICT (trip_id, user_id, module)
			DO UPDATE SET value = EXCLUDED.value;
		";

		await connection.ExecuteAsync(sql, participantPermission, transaction).ConfigureAwait(false);
	}

	#endregion
}

[Table("participants")]
public class ParticipantDao
{
	[ExplicitKey]
	public Guid trip_id { get; set; }
	[ExplicitKey]
	public Guid user_id { get; set; }
	public bool is_admin { get; set; }
	public bool active { get; set; }
	public DateTime created_at { get; set; }
	public DateTime updated_at { get; set; }

	public ParticipantDao() { }

	public static ParticipantDao FromEntitie(Participant entitie) => new()
	{
		trip_id = entitie.TripId,
		user_id = entitie.UserId,
		is_admin = entitie.IsAdmin,
		active = entitie.Active,
		created_at = entitie.CreatedAt,
		updated_at = entitie.UpdatedAt
	};

	public Participant Export() => new(
		trip_id,
		user_id,
		is_admin,
		active,
		created_at,
		updated_at
	);
}

[Table("participant_permissions")]
public class ParticipantPermissionDao
{
	[ExplicitKey]
	public Guid trip_id { get; set; }
	[ExplicitKey]
	public Guid user_id { get; set; }
	[ExplicitKey]
	public string module { get; set; }
	public string value { get; set; }

	public ParticipantPermissionDao() { }

	public static ParticipantPermissionDao FromEntitie(ParticipantPermission entitie) => new()
	{
		trip_id = entitie.TripId,
		user_id = entitie.UserId,
		module = entitie.Module,
		value = entitie.Value,
	};

	public ParticipantPermission Export() => new(
		trip_id,
		user_id,
		module,
		value
	);
}
