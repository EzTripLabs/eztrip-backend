using System.Data;
using Dapper;
using Dapper.Contrib.Extensions;
using Trips.Domain.Entities.Trip.RoadMap;
using Trips.Domain.Repositories;

namespace Trips.Infrastructure.Repositories;

public class RoadMapRepository : IRoadMapRepository
{
	private readonly IDbConnection connection;
	private readonly IDbTransaction transaction;

	public RoadMapRepository(IDbConnection connection, IDbTransaction transaction = null)
	{
		this.connection = connection;
		this.transaction = transaction;
	}

	private const string InsertSql = @"
		INSERT INTO road_maps (id, trip_id, date, name, address, description, avg_cost, created_at, updated_at)
		VALUES (@id, @trip_id, @date, @name, @address, @description, @avg_cost, @created_at, @updated_at)
	";

	public async Task Insert(RoadMap roadMap)
	{
		var dao = RoadMapDao.FromEntity(roadMap);
		await connection.ExecuteAsync(InsertSql, dao, transaction).ConfigureAwait(false);
	}

	public async Task BulkInsert(IEnumerable<RoadMap> roadMaps)
	{
		var daos = roadMaps.Select(RoadMapDao.FromEntity).ToList();
		if (daos.Count == 0) return;

		var values = string.Join(", ", daos.Select((_, i) =>
			$"(@id{i}, @trip_id{i}, @date{i}, @name{i}, @address{i}, @description{i}, @avg_cost{i}, @created_at{i}, @updated_at{i})"));

		var sql = $@"
			INSERT INTO road_maps (id, trip_id, date, name, address, description, avg_cost, created_at, updated_at)
			VALUES {values}";

		var parameters = new DynamicParameters();
		for (int i = 0; i < daos.Count; i++)
		{
			parameters.Add($"id{i}", daos[i].id);
			parameters.Add($"trip_id{i}", daos[i].trip_id);
			parameters.Add($"date{i}", daos[i].date);
			parameters.Add($"name{i}", daos[i].name);
			parameters.Add($"address{i}", daos[i].address);
			parameters.Add($"description{i}", daos[i].description);
			parameters.Add($"avg_cost{i}", daos[i].avg_cost);
			parameters.Add($"created_at{i}", daos[i].created_at);
			parameters.Add($"updated_at{i}", daos[i].updated_at);
		}

		await connection.ExecuteAsync(sql, parameters, transaction).ConfigureAwait(false);
	}

	public async Task<RoadMap?> FindById(Guid id)
	{
		var sql = @"SELECT * FROM road_maps WHERE id = @id";
		var result = await connection.QueryFirstOrDefaultAsync<RoadMapDao>(sql, param: new { id }, transaction).ConfigureAwait(false);
		return result?.Export();
	}

	public async Task<IEnumerable<RoadMap>> FindByTripId(Guid tripId)
	{
		var sql = @"
			SELECT * FROM road_maps
			WHERE trip_id = @tripId
			ORDER BY date
		";
		var result = await connection.QueryAsync<RoadMapDao>(sql, param: new { tripId }, transaction).ConfigureAwait(false);
		return result.Select(dao => dao.Export());
	}

	private const string UpdateSql = @"
		UPDATE road_maps
		SET date = @date, name = @name, address = @address,
			description = @description, avg_cost = @avg_cost, updated_at = @updated_at
		WHERE id = @id
	";

	public async Task Update(RoadMap roadMap)
	{
		var dao = RoadMapDao.FromEntity(roadMap);
		await connection.ExecuteAsync(UpdateSql, dao, transaction).ConfigureAwait(false);
	}

	public async Task Delete(Guid id)
	{
		var sql = @"DELETE FROM road_maps WHERE id = @id";
		await connection.ExecuteAsync(sql, new { id }, transaction).ConfigureAwait(false);
	}

	public async Task DeleteByTripId(Guid tripId)
	{
		var sql = @"DELETE FROM road_maps WHERE trip_id = @tripId";
		await connection.ExecuteAsync(sql, new { tripId }, transaction).ConfigureAwait(false);
	}
}

[Table("road_maps")]
public class RoadMapDao
{
	[ExplicitKey]
	public Guid id { get; set; }
	public Guid trip_id { get; set; }
	public DateTime date { get; set; }
	public string name { get; set; }
	public string? address { get; set; }
	public string? description { get; set; }
	public string? avg_cost { get; set; }
	public DateTime created_at { get; set; }
	public DateTime updated_at { get; set; }

	public RoadMapDao() { }

	public static RoadMapDao FromEntity(RoadMap entity) => new()
	{
		id = entity.Id,
		trip_id = entity.TripId,
		date = entity.Date,
		name = entity.Name,
		address = entity.Address,
		description = entity.Description,
		avg_cost = entity.AvgCost,
		created_at = entity.CreatedAt,
		updated_at = entity.UpdatedAt,
	};

	public RoadMap Export() => new(
		id,
		trip_id,
		date,
		name,
		address,
		description,
		avg_cost,
		created_at,
		updated_at
	);
}
