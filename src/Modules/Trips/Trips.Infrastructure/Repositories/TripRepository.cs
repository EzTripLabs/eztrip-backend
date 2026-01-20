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
		var dao = TripDao.FromEntitie(trip);

		await connection.InsertAsync(dao, transaction).ConfigureAwait(false);
	}

	public async Task Update(Trip trip)
	{
		var dao = TripDao.FromEntitie(trip);

		await connection.UpdateAsync(dao, transaction).ConfigureAwait(false);
	}

	public async Task<Trip> FindById(Guid id)
	{
		var sql = @"
			SELECT * FROM trips t WHERE t.id = @id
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
			ORDER BY
				t.name ASC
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

	public TripDao() { }

	public static TripDao FromEntitie(Trip entitie) => new()
	{
		id = entitie.Id,
		name = entitie.Name,
		destination = entitie.Destination,
		start_at = entitie.StartAt,
		end_at = entitie.EndAt,
		finished = entitie.Finished,
		created_by = entitie.CreatedBy,
		created_at = entitie.CreatedAt,
		updated_at = entitie.UpdatedAt,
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
		updated_at
	);
}

[Table("trip_permissions")]
public class TripPermissionDao
{
	[ExplicitKey]
	public Guid trip_id { get; set; }
	[ExplicitKey]
	public string permissions { get; set; }

	public TripPermissionDao() { }

	public static TripPermissionDao FromEntitie(TripPermissions entitie) => new()
	{
		trip_id = entitie.TripId,
		permissions = JsonConvert.SerializeObject(entitie.Permissions),
	};

	public TripPermissions Export() => new(
		trip_id,
		permissions: JsonConvert.DeserializeObject<IEnumerable<Permission>>(permissions)
	);
}
