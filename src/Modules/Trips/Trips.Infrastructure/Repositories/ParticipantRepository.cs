using System.Data;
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
		var dao = ParticipantDao.FromEntity(participant);

		await connection.InsertAsync(dao, transaction).ConfigureAwait(false);
	}

	public async Task Update(Participant participant)
	{
		var dao = ParticipantDao.FromEntity(participant);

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

	public async Task<ParticipantSummary> FindSummaryByTripIdAndUserId(Guid tripId, Guid userId)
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
			WHERE p.trip_id = @tripId AND p.user_id = @userId AND p.active IS TRUE
		";

		var result = await connection.QueryFirstOrDefaultAsync<ParticipantSummary>(
			sql,
			param: new { tripId, userId },
			transaction
		).ConfigureAwait(false);

		return result;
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
			WHERE p.trip_id = ANY(@tripsIds) AND p.active IS TRUE
			ORDER BY u.name ASC, p.user_id ASC
		";

		var result = await connection.QueryAsync<ParticipantSummary>(
			sql,
			param: new { tripsIds = tripsIds.ToArray() },
			transaction
		).ConfigureAwait(false);

		return result;
	}

	public async Task<IEnumerable<Guid>> FindAllUsersIdsByTripId(Guid tripId)
	{
		var sql = @"
			SELECT p.user_id FROM participants p WHERE p.trip_id = @tripId AND p.active IS TRUE
		";

		var result = await connection.QueryAsync<Guid>(
			sql,
			param: new { tripId },
			transaction
		).ConfigureAwait(false);

		return result;
	}

	public async Task<IEnumerable<Guid>> FindAllTripsIdsByUserId(Guid userId)
	{
		var sql = @"
			SELECT
				p.trip_id
			FROM
				participants p
			INNER JOIN trips t ON
				t.id = p.trip_id
			WHERE
				p.user_id = @userId
				AND p.active IS TRUE
				AND t.deleted_at is null
		";

		var result = await connection.QueryAsync<Guid>(
			sql,
			param: new { userId },
			transaction
		).ConfigureAwait(false);

		return result;
	}

	public async Task<bool> IsParticipant(Guid tripId, Guid userId)
	{
		var sql = @"
			SELECT 1 FROM participants p
			WHERE
				p.trip_id = @tripId
				AND p.user_id = @userId
				AND p.active IS TRUE
		";

		var result = await connection.ExecuteScalarAsync<bool>(
			sql,
			param: new { tripId, userId },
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

	public async Task<IEnumerable<Guid>> FindUsersIdsByTripIdAndPermission(Guid tripId, string module)
	{
		var sql = @"
			SELECT
				p.is_admin as IsAdmin,
				p.user_id as UserId,
				pp.permissions as Permissions
			FROM participants p
			INNER JOIN participant_permissions pp ON
				p.trip_id = pp.trip_id AND p.user_id = pp.user_id
			WHERE pp.trip_id = @tripId
		";

		var result = await connection.QueryAsync<(bool IsAdmin, Guid UserId, string Permissions)>(
			sql,
			param: new { tripId, module },
			transaction
		).ConfigureAwait(false);

		var tripPermissions = await FindTripPermissons(tripId).ConfigureAwait(false);

		var targetPermission = new Permission { Module = module, Value = PermissionValue.True };

		return result
			.Select((r) =>
				{
					var permissionsDictionary = JsonConvert.DeserializeObject<Dictionary<string, string>>(r.Permissions);

					var permissions = permissionsDictionary.Select(
						(keyValuePair) => new Permission(keyValuePair.Key, keyValuePair.Value)
					);

					return (r.IsAdmin, r.UserId, Permissions: permissions.FillWithDefaults(tripPermissions));
				}
			)
			.Where(r => r.IsAdmin || r.Permissions.Contains(targetPermission))
			.Select(r => r.UserId);
	}

	private async Task<IEnumerable<Permission>> FindTripPermissons(Guid tripId)
	{
		var sql = @"
			SELECT tp.permissions FROM trip_permissions tp
			WHERE tp.trip_id = @tripId
		";

		var permissionsJson = await connection.ExecuteScalarAsync<string>(
			sql,
			param: new { tripId },
			transaction
		).ConfigureAwait(false);

		if (permissionsJson is null)
			return DefaultPermissions.ForCommonParticipant();

		var permissionsDictionary = JsonConvert.DeserializeObject<Dictionary<string, string>>(permissionsJson);

		var permissions = permissionsDictionary.Select(
			(keyValuePair) => new Permission(keyValuePair.Key, keyValuePair.Value)
		);

		return permissions.FillWithDefaults();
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
	public decimal? budget { get; set; }
	public string? budget_currency { get; set; }

	public ParticipantDao() { }

	public static ParticipantDao FromEntity(Participant entity) => new()
	{
		trip_id = entity.TripId,
		user_id = entity.UserId,
		is_admin = entity.IsAdmin,
		active = entity.Active,
		created_at = entity.CreatedAt,
		updated_at = entity.UpdatedAt,
		budget = entity.Budget,
		budget_currency = entity.BudgetCurrency
	};

	public Participant Export() => new(
		trip_id,
		user_id,
		is_admin,
		active,
		created_at,
		updated_at,
		budget,
		budget_currency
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

	public static ParticipantPermissionDao FromEntity(ParticipantPermissions entity) => new()
	{
		trip_id = entity.TripId,
		user_id = entity.UserId,
		permissions = JsonConvert.SerializeObject(entity.Permissions),
	};

	public ParticipantPermissions Export() => new(
		trip_id,
		user_id,
		permissions: DeserializePermissions(permissions)
	);

	private static IEnumerable<Permission> DeserializePermissions(string permissionsJson)
	{
		var permissionsDictionary = JsonConvert.DeserializeObject<Dictionary<string, string>>(permissionsJson);

		var participantPermissions = permissionsDictionary.Select(
			(keyValuePair) => new Permission(keyValuePair.Key, keyValuePair.Value)
		);

		return participantPermissions.FillWithDefaults();
	}
}
