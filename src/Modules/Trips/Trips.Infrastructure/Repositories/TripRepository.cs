using System.Data;
using Dapper;
using Dapper.Contrib.Extensions;
using Newtonsoft.Json;
using Trips.Domain.Entities.Trip;
using Trips.Domain.Entities.Trip.Permissions;
using Trips.Domain.Repositories;
using Trips.Domain.ValueObjects;

namespace Trips.Infrastructure.Repositories;

public class TripRepository : ITripRepository
{
	private readonly IDbConnection connection;
	private readonly IDbTransaction transaction;

	public TripRepository(IDbConnection connection, IDbTransaction transaction = null)
	{
		this.connection = connection;
		this.transaction = transaction;
	}

	public async Task Insert(Trip trip)
	{
		var dao = TripDao.FromEntity(trip);

		await connection.InsertAsync(dao, transaction).ConfigureAwait(false);
	}

	public async Task Update(Trip trip)
	{
		var dao = TripDao.FromEntity(trip);

		await connection.UpdateAsync(dao, transaction).ConfigureAwait(false);
	}

	public async Task<Trip> FindById(Guid id)
	{
		var sql = @"
			SELECT * FROM trips t WHERE t.id = @id AND t.deleted_at IS NULL
		";

		var result = await connection.QueryFirstOrDefaultAsync<TripDao>(sql, param: new { id }, transaction).ConfigureAwait(false);

		return result?.Export();
	}

	public async Task<IEnumerable<Trip>> FindAllByUserId(Guid userId)
	{
		var sql = @"
			SELECT t.*
			FROM trips t
			INNER JOIN participants p ON
				t.id = p.trip_id
			INNER JOIN users u ON
				p.user_id = u.id
				AND p.active IS TRUE
			WHERE
				u.id = @userId
				AND t.deleted_at IS NULL
			ORDER BY
				t.updated_at DESC
		";

		var result = await connection.QueryAsync<TripDao>(sql, param: new { userId }, transaction).ConfigureAwait(false);

		return result.Select(r => r.Export());
	}


	#region Permissions

	public async Task UpsertPermissions(TripPermissions tripPermissions)
	{
		var sql = @"
			INSERT INTO trip_permissions (trip_id, permissions)
			VALUES (@tripId, @permissions::jsonb)
			ON CONFLICT (trip_id)
			DO UPDATE SET permissions = @permissions::jsonb;
		";

		var permissionsDictionary = new Dictionary<string, string>(
			tripPermissions.Permissions.Select(p => new KeyValuePair<string, string>(p.Module, p.Value))
		);

		await connection.ExecuteAsync(
			sql,
			param: new
			{
				tripId = tripPermissions.TripId,
				permissions = JsonConvert.SerializeObject(permissionsDictionary)
			},
			transaction
		).ConfigureAwait(false);
	}

	public async Task<TripPermissions> FindTripPermissons(Guid tripId)
	{
		var sql = @"
			SELECT * FROM trip_permissions tp
			WHERE tp.trip_id = @tripId
		";

		var tripPermissions = await connection.QuerySingleOrDefaultAsync<TripPermissionsDao>(
			sql,
			param: new { tripId },
			transaction
		).ConfigureAwait(false);

		if (tripPermissions is null)
			return null;

		return tripPermissions.Export();
	}

	#endregion
}

[Table("trips")]
public class TripDao
{
	[ExplicitKey]
	public Guid id { get; set; }
	public string name { get; set; }
	public string destination { get; set; }
	public DateTime start_at { get; set; }
	public DateTime end_at { get; set; }
	public bool finished { get; set; }
	public Guid created_by { get; private set; }
	public DateTime created_at { get; set; }
	public DateTime updated_at { get; set; }
	public DateTime? deleted_at { get; set; }

	public TripDao() { }

	public static TripDao FromEntity(Trip entity) => new()
	{
		id = entity.Id,
		name = entity.Name,
		destination = entity.Destination,
		start_at = entity.StartAt,
		end_at = entity.EndAt,
		finished = entity.Finished,
		created_by = entity.CreatedBy,
		created_at = entity.CreatedAt,
		updated_at = entity.UpdatedAt,
		deleted_at = entity.DeletedAt,
	};

	public Trip Export() => new(
		id,
		name,
		destination,
		start_at,
		end_at,
		finished,
		created_by,
		created_at,
		updated_at,
		deleted_at
	);
}

[Table("trip_permissions")]
public class TripPermissionsDao
{
	[ExplicitKey]
	public Guid trip_id { get; set; }
	public string permissions { get; set; }

	public TripPermissionsDao() { }

	public static TripPermissionsDao FromEntity(TripPermissions entity) => new()
	{
		trip_id = entity.TripId,
		permissions = JsonConvert.SerializeObject(entity.Permissions),
	};

	public TripPermissions Export() => new(
		trip_id,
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
