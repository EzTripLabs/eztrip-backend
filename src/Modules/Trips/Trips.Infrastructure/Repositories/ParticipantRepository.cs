using System.Data;
using System.Linq;
using Dapper;
using Dapper.Contrib.Extensions;
using Newtonsoft.Json;
using Trips.Domain.Aggregates.Trip.Participant;
using Trips.Domain.Entities.Trip.Participant;
using Trips.Domain.Entities.Trip.Permissions;
using Trips.Domain.Repositories;
using Trips.Domain.ValueObjects;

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

		await connection.UpdateAsync(dao, transaction).ConfigureAwait(false);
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

	public async Task UpsertPermissions(ParticipantPermissions participantPermissions)
	{
		var sql = @"
			INSERT INTO participant_permissions (trip_id, user_id, permissions)
			VALUES (@tripId, @userId, @permissions::jsonb)
			ON CONFLICT (trip_id, user_id)
			DO UPDATE SET permissions = @permissions::jsonb
		";

		var permissionsDictionary = new Dictionary<string, string>(
			participantPermissions.Permissions.Select(p => new KeyValuePair<string, string>(p.Module, p.Value))
		);

		await connection.ExecuteAsync(
			sql,
			param: new
			{
				tripId = participantPermissions.TripId,
				userId = participantPermissions.UserId,
				permissions = JsonConvert.SerializeObject(permissionsDictionary),
			},
			transaction
		).ConfigureAwait(false);
	}

	public async Task<bool> HasPermission(Guid tripId, Guid userId, string module)
	{
		var sql = @"
			SELECT 1 FROM participant_permissions
			WHERE
				trip_id = @tripId
				AND user_id = @userId
				AND permissions->>@module = 'true'
		";

		return await connection.ExecuteScalarAsync<bool>(
			sql,
			param: new { tripId, userId, module },
			transaction
		).ConfigureAwait(false);
	}

	public async Task<IEnumerable<Permission>> FindPermissions(Guid tripId, Guid userId)
	{
		var sql = @"
			SELECT pp.permissions FROM participant_permissions pp
			WHERE
				trip_id = @tripId
				AND user_id = @userId
		";

		var permissionsJson = await connection.ExecuteScalarAsync<string>(
			sql,
			param: new { tripId, userId },
			transaction
		).ConfigureAwait(false);

		var permissionsDictionary = JsonConvert.DeserializeObject<Dictionary<string, string>>(permissionsJson);

		var participantPermissions = permissionsDictionary.Select(
			(keyValuePair) => new Permission(keyValuePair.Key, keyValuePair.Value)
		);

		return participantPermissions;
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
	public string permissions { get; set; }

	public ParticipantPermissionDao() { }

	public static ParticipantPermissionDao FromEntitie(ParticipantPermissions entitie) => new()
	{
		trip_id = entitie.TripId,
		user_id = entitie.UserId,
		permissions = JsonConvert.SerializeObject(entitie.Permissions),
	};

	public ParticipantPermissions Export() => new(
		trip_id,
		user_id,
		permissions: JsonConvert.DeserializeObject<IEnumerable<Permission>>(permissions)
	);
}
