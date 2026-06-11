using System.Data;
using Dapper;
using Dapper.Contrib.Extensions;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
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
		INSERT INTO events (id, trip_id, start_at, end_at, name, address, description, created_by, metadata, created_at, updated_at)
		VALUES (@id, @trip_id, @start_at, @end_at, @name, @address, @description, @created_by, @metadata::jsonb, @created_at, @updated_at)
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
			$"(@id{i}, @trip_id{i}, @start_at{i}, @end_at{i}, @name{i}, @address{i}, @description{i}, @created_by{i}, @metadata{i}::jsonb, @created_at{i}, @updated_at{i})"));

		var sql = $@"
			INSERT INTO events (id, trip_id, start_at, end_at, name, address, description, created_by, metadata, created_at, updated_at)
			VALUES {values}";

		var parameters = new DynamicParameters();
		for (int i = 0; i < daos.Count; i++)
		{
			parameters.Add($"id{i}", daos[i].id);
			parameters.Add($"trip_id{i}", daos[i].trip_id);
			parameters.Add($"start_at{i}", daos[i].start_at);
			parameters.Add($"end_at{i}", daos[i].end_at);
			parameters.Add($"name{i}", daos[i].name);
			parameters.Add($"address{i}", daos[i].address);
			parameters.Add($"description{i}", daos[i].description);
			parameters.Add($"created_by{i}", daos[i].created_by);
			parameters.Add($"metadata{i}", daos[i].metadata);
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
			ORDER BY start_at
		";
		var result = await connection.QueryAsync<EventDao>(sql, param: new { tripId }, transaction).ConfigureAwait(false);
		return result.Select(dao => dao.Export());
	}

	public async Task<IEnumerable<Guid>> FindEventExpensesIds(Guid eventId)
	{
		var sql = @"
			SELECT
				e.id
			FROM expenses e
			WHERE
				e.event_id = @eventId
			ORDER BY
				e.created_at ASC
		";

		return await connection.QueryAsync<Guid>(
			sql,
			new { eventId },
			transaction
		);
	}

	public async Task<Dictionary<Guid, IEnumerable<Guid>>> FindEventsExpensesIds(IEnumerable<Guid> eventsIds)
	{
		var sql = @"
			SELECT
				e.event_id,
				e.id
			FROM expenses e
			WHERE
				e.id = ANY(@eventsIds)
			ORDER BY
				e.event_id ASC, e.created_at ASC
		";

		var rows = await connection.QueryAsync<(Guid EventId, Guid ExpenseId)>(
			sql,
			new { eventsIds },
			transaction
		);

		return rows
			.GroupBy(x => x.EventId)
			.ToDictionary(
				g => g.Key,
				g => g.Select(x => x.ExpenseId)
			);
	}

	private const string UpdateSql = @"
		UPDATE events
		SET start_at = @start_at, end_at = @end_at, name = @name, address = @address,
			description = @description, metadata = @metadata::jsonb, updated_at = @updated_at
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
	public string name { get; set; }
	public string description { get; set; }
	public string address { get; set; }
	public DateTime start_at { get; set; }
	public DateTime? end_at { get; set; }
	public string metadata { get; set; }
	public Guid? created_by { get; set; }
	public DateTime created_at { get; set; }
	public DateTime updated_at { get; set; }

	public EventDao() { }

	public static EventDao FromEntity(Event entity) => new()
	{
		id = entity.Id,
		trip_id = entity.TripId,
		start_at = entity.StartAt,
		end_at = entity.EndAt,
		name = entity.Name,
		address = entity.Address,
		description = entity.Description,
		created_by = entity.CreatedBy,
		metadata = JsonConvert.SerializeObject(
			entity.Metadata,
			new JsonSerializerSettings
			{
				ContractResolver = new CamelCasePropertyNamesContractResolver()
			}
		),
		created_at = entity.CreatedAt,
		updated_at = entity.UpdatedAt,
	};

	public Event Export() => new(
		id: id,
		tripId: trip_id,
		name: name,
		description: description,
		address: address,
		startAt: start_at,
		endAt: end_at,
		metadata: JsonConvert.DeserializeObject<Dictionary<string, string>>(
			metadata
		),
		createdBy: created_by,
		createdAt: created_at,
		updatedAt: updated_at
	);
}
