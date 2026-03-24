using System.Data;
using Dapper;
using Dapper.Contrib.Extensions;
using Trips.Domain.Entities.Trip.Event;
using Trips.Domain.Repositories;

namespace Trips.Infrastructure.Repositories;

public class EventRepository : IEventRepository
{
	private readonly IDbConnection connection;
	private readonly IDbTransaction transaction;

	public EventRepository(IDbConnection connection, IDbTransaction transaction = null)
	{
		this.connection = connection;
		this.transaction = transaction;
	}

	private const string InsertSql = @"
		INSERT INTO events (id, trip_id, date, name, address, description, avg_cost, created_at, updated_at)
		VALUES (@id, @trip_id, @date, @name, @address, @description, @avg_cost, @created_at, @updated_at)
	";

	public async Task Insert(Event ev)
	{
		var dao = EventDao.FromEntity(ev);
		await connection.ExecuteAsync(InsertSql, dao, transaction).ConfigureAwait(false);
	}

	public async Task BulkInsert(IEnumerable<Event> events)
	{
		var daos = events.Select(EventDao.FromEntity).ToList();
		if (daos.Count == 0) return;

		var values = string.Join(", ", daos.Select((_, i) =>
			$"(@id{i}, @trip_id{i}, @date{i}, @name{i}, @address{i}, @description{i}, @avg_cost{i}, @created_at{i}, @updated_at{i})"));

		var sql = $@"
			INSERT INTO events (id, trip_id, date, name, address, description, avg_cost, created_at, updated_at)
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

	public async Task<Event?> FindById(Guid id)
	{
		var sql = @"SELECT * FROM events WHERE id = @id";
		var result = await connection.QueryFirstOrDefaultAsync<EventDao>(sql, param: new { id }, transaction).ConfigureAwait(false);
		return result?.Export();
	}

	public async Task<IEnumerable<Event>> FindByTripId(Guid tripId)
	{
		var sql = @"
			SELECT * FROM events
			WHERE trip_id = @tripId
			ORDER BY date
		";
		var result = await connection.QueryAsync<EventDao>(sql, param: new { tripId }, transaction).ConfigureAwait(false);
		return result.Select(dao => dao.Export());
	}

	private const string UpdateSql = @"
		UPDATE events
		SET date = @date, name = @name, address = @address,
			description = @description, avg_cost = @avg_cost, updated_at = @updated_at
		WHERE id = @id
	";

	public async Task Update(Event ev)
	{
		var dao = EventDao.FromEntity(ev);
		await connection.ExecuteAsync(UpdateSql, dao, transaction).ConfigureAwait(false);
	}

	public async Task Delete(Guid id)
	{
		var sql = @"DELETE FROM events WHERE id = @id";
		await connection.ExecuteAsync(sql, new { id }, transaction).ConfigureAwait(false);
	}

	public async Task DeleteByTripId(Guid tripId)
	{
		var sql = @"DELETE FROM events WHERE trip_id = @tripId";
		await connection.ExecuteAsync(sql, new { tripId }, transaction).ConfigureAwait(false);
	}
}

[Table("events")]
public class EventDao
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

	public EventDao() { }

	public static EventDao FromEntity(Event entity) => new()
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

	public Event Export() => new(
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
