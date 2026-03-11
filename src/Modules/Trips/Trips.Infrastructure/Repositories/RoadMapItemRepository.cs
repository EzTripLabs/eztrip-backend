using System.Data;
using Dapper;
using Dapper.Contrib.Extensions;
using Trips.Domain.Entities.Trip.RoadMap;
using Trips.Domain.Repositories;

namespace Trips.Infrastructure.Repositories;

public class RoadMapItemRepository : IRoadMapItemRepository
{
	private readonly IDbConnection connection;
	private readonly IDbTransaction transaction;

	public RoadMapItemRepository(IDbConnection connection, IDbTransaction transaction = null)
	{
		this.connection = connection;
		this.transaction = transaction;
	}

	private const string InsertSql = @"
		INSERT INTO road_map_items (id, road_map_id, date, name, expected_time, address, description, avg_cost, created_at, updated_at)
		VALUES (@id, @road_map_id, @date, @name, @expected_time, @address, @description, @avg_cost, @created_at, @updated_at)
	";

	public async Task Insert(RoadMapItem item)
	{
		var dao = RoadMapItemDao.FromEntity(item);

		await connection.ExecuteAsync(InsertSql, dao, transaction).ConfigureAwait(false);
	}

	public async Task BulkInsert(IEnumerable<RoadMapItem> items)
	{
		var daos = items.Select(RoadMapItemDao.FromEntity).ToList();

		foreach (var dao in daos)
		{
			await connection.ExecuteAsync(InsertSql, dao, transaction).ConfigureAwait(false);
		}
	}

	public async Task<RoadMapItem?> FindById(Guid id)
	{
		var sql = @"SELECT * FROM road_map_items WHERE id = @id";

		var result = await connection.QueryFirstOrDefaultAsync<RoadMapItemDao>(sql, param: new { id }, transaction).ConfigureAwait(false);

		return result?.Export();
	}

	public async Task<IEnumerable<RoadMapItem>> FindByRoadMapId(Guid roadMapId)
	{
		var sql = @"
            SELECT * FROM road_map_items rmi
            WHERE rmi.road_map_id = @roadMapId
            ORDER BY rmi.date, rmi.expected_time
        ";

		var result = await connection.QueryAsync<RoadMapItemDao>(sql, param: new { roadMapId }, transaction).ConfigureAwait(false);

		return result.Select(dao => dao.Export());
	}

	private const string UpdateSql = @"
		UPDATE road_map_items
		SET date = @date, name = @name, expected_time = @expected_time, address = @address,
			description = @description, avg_cost = @avg_cost, updated_at = @updated_at
		WHERE id = @id
	";

	public async Task Update(RoadMapItem item)
	{
		var dao = RoadMapItemDao.FromEntity(item);

		await connection.ExecuteAsync(UpdateSql, dao, transaction).ConfigureAwait(false);
	}

	public async Task Delete(Guid id)
	{
		var sql = @"DELETE FROM road_map_items WHERE id = @id";

		await connection.ExecuteAsync(sql, new { id }, transaction).ConfigureAwait(false);
	}
}

[Table("road_map_items")]
public class RoadMapItemDao
{
	[ExplicitKey]
	public Guid id { get; set; }
	public Guid road_map_id { get; set; }
	public DateTime date { get; set; }
	public string name { get; set; }
	public string expected_time { get; set; }
	public string? address { get; set; }
	public string? description { get; set; }
	public string? avg_cost { get; set; }
	public DateTime created_at { get; set; }
	public DateTime updated_at { get; set; }

	public RoadMapItemDao() { }

	public static RoadMapItemDao FromEntity(RoadMapItem entity) => new()
	{
		id = entity.Id,
		road_map_id = entity.RoadMapId,
		date = entity.Date,
		name = entity.Name,
		expected_time = entity.ExpectedTime.ToString("HH:mm:ss"),
		address = entity.Address,
		description = entity.Description,
		avg_cost = entity.AvgCost,
		created_at = entity.CreatedAt,
		updated_at = entity.UpdatedAt,
	};

	public RoadMapItem Export() => new(
		id,
		road_map_id,
		date,
		name,
		TimeOnly.Parse(expected_time),
		address,
		description,
		avg_cost,
		created_at,
		updated_at
	);
}
