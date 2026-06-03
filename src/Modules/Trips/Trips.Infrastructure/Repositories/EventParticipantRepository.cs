using System.Data;
using Dapper;
using Trips.Domain.Repositories;

namespace Trips.Infrastructure.Repositories;

public class EventParticipantRepository : IEventParticipantRepository
{
	private readonly IDbConnection connection;
	private readonly IDbTransaction transaction;

	public EventParticipantRepository(IDbConnection connection, IDbTransaction transaction = null)
	{
		this.connection = connection;
		this.transaction = transaction;
	}

	public async Task BulkInsert(Guid eventId, IEnumerable<Guid> userIds)
	{
		var userIdsList = userIds.ToList();
		if (userIdsList.Count == 0) return;

		var values = string.Join(", ", userIdsList.Select((_, i) => $"(@eventId, @userId{i})"));

		var sql = $"INSERT INTO event_participants (event_id, user_id) VALUES {values}";

		var parameters = new DynamicParameters();
		parameters.Add("eventId", eventId);
		for (int i = 0; i < userIdsList.Count; i++)
		{
			parameters.Add($"userId{i}", userIdsList[i]);
		}

		await connection.ExecuteAsync(sql, parameters, transaction).ConfigureAwait(false);
	}

	public async Task Delete(Guid eventId, Guid userId)
	{
		var sql = "DELETE FROM event_participants WHERE event_id = @eventId AND user_id = @userId";
		await connection.ExecuteAsync(sql, new { eventId, userId }, transaction).ConfigureAwait(false);
	}

	public async Task DeleteByEventId(Guid eventId)
	{
		var sql = "DELETE FROM event_participants WHERE event_id = @eventId";
		await connection.ExecuteAsync(sql, new { eventId }, transaction).ConfigureAwait(false);
	}

	public async Task<IEnumerable<Guid>> FindUserIdsByEventId(Guid eventId)
	{
		var sql = @"
			SELECT p.user_id
			FROM events e
			INNER JOIN event_participants ep ON
				e.id = ep.event_id
			INNER JOIN participants p ON
				p.trip_id = e.trip_id
				AND p.user_id = ep.user_id
				AND p.active = TRUE
			WHERE
				e.id = @eventId";

		return await connection.QueryAsync<Guid>(sql, new { eventId }, transaction).ConfigureAwait(false);
	}
}
