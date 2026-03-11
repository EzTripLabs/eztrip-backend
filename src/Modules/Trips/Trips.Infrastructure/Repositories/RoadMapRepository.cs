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

	public async Task Insert(RoadMap roadMap)
	{
		var dao = RoadMapDao.FromEntity(roadMap);

		await connection.InsertAsync(dao, transaction).ConfigureAwait(false);
	}

	public async Task<RoadMap> FindByTripId(Guid tripId)
	{
		var sql = @"
            SELECT * FROM road_maps rm WHERE rm.trip_id = @tripId
        ";

		var result = await connection.QueryFirstOrDefaultAsync<RoadMapDao>(sql, param: new { tripId }, transaction).ConfigureAwait(false);

		return result?.Export();
	}
}

[Table("road_maps")]
public class RoadMapDao
{
	[ExplicitKey]
	public Guid id { get; set; }
	public Guid trip_id { get; set; }
	public DateTime created_at { get; set; }
	public DateTime updated_at { get; set; }

	public RoadMapDao() { }

	public static RoadMapDao FromEntity(RoadMap entity) => new()
	{
		id = entity.Id,
		trip_id = entity.TripId,
		created_at = entity.CreatedAt,
		updated_at = entity.UpdatedAt,
	};

	public RoadMap Export() => new(
		id,
		trip_id,
		created_at,
		updated_at
	);
}
