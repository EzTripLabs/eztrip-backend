using System.Data;
using Dapper;
using Dapper.Contrib.Extensions;
using Trips.Domain.Entities.User.Notification;
using Trips.Domain.Repositories;

namespace Trips.Infrastructure.Repositories;

public class NotificationRepository : INotificationRepository
{
	private readonly IDbConnection connection;
	private readonly IDbTransaction transaction;

	public NotificationRepository(IDbConnection connection, IDbTransaction transaction = null)
	{
		this.connection = connection;
		this.transaction = transaction;
	}

	public async Task BulkInsert(IEnumerable<Notification> notifications)
	{
		var daos = notifications
			.Select(NotificationDao.FromEntity)
			.ToArray();

		if (daos.Length == 0)
			return;

		var sql = @"
			INSERT INTO notifications (
				id,
				trip_id,
				user_id,
				type,
				reference_id,
				status,
				payload_json,
				created_at,
				status_changed_at
			)
			VALUES (
				@id,
				@trip_id,
				@user_id,
				@type,
				@reference_id,
				@status,
				@payload_json::jsonb,
				@created_at,
				@status_changed_at
			);
		";


		await connection.ExecuteAsync(
			sql,
			daos,
			transaction
		).ConfigureAwait(false);
	}


	public async Task<Notification?> FindById(Guid notificationId)
	{
		var sql = @"
			SELECT *
			FROM notifications
			WHERE id = @notificationId
		";

		var result = await connection.QueryFirstOrDefaultAsync<NotificationDao>(
			sql,
			new { notificationId },
			transaction
		).ConfigureAwait(false);

		return result?.Export();
	}

	public async Task<IEnumerable<Notification>> FindByUserId(
		Guid userId,
		NotificationStatus? status = null
	)
	{
		var statusCondition = status is not null ? "AND n.status = @status" : string.Empty;

		var sql = $@"
			SELECT *
			FROM notifications n
			WHERE
				n.user_id = @userId
				{statusCondition}
			ORDER BY n.created_at DESC
		";

		var result = await connection.QueryAsync<NotificationDao>(
			sql,
			param: new { userId },
			transaction
		).ConfigureAwait(false);

		return result.Select(x => x.Export());
	}

	public async Task<IEnumerable<Notification>> FindByUserIdAndTripId(
		Guid userId,
		Guid tripId,
		NotificationStatus? status = null
	)
	{
		var statusCondition = status is not null ? "AND n.status = @status" : string.Empty;

		var sql = $@"
			SELECT *
			FROM notifications n
			WHERE
				n.user_id = @userId
				AND n.trip_id = @tripId
				{statusCondition}
			ORDER BY n.created_at DESC
		";

		var result = await connection.QueryAsync<NotificationDao>(
			sql,
			param: new { userId, tripId },
			transaction
		).ConfigureAwait(false);

		return result.Select(x => x.Export());
	}

	/// <summary>
	/// Resolve todas as notificações ligadas a uma entidade de domínio
	/// Ex: AccessRequest aprovado/rejeitado
	/// </summary>
	public async Task ResolveByReference(
		NotificationType type,
		Guid referenceId
	)
	{
		var sql = @"
			UPDATE notifications
			SET
				status = @resolvedStatus,
				status_changed_at = @now
			WHERE
				type = @type
				AND reference_id = @referenceId
				AND status != @resolvedStatus
		";

		await connection.ExecuteAsync(
			sql,
			new
			{
				type,
				referenceId,
				resolvedStatus = NotificationStatus.Resolved,
				now = DateTime.UtcNow
			},
			transaction
		).ConfigureAwait(false);
	}
}

[Table("notifications")]
public class NotificationDao
{
	[ExplicitKey]
	public Guid id { get; private set; }

	public Guid? trip_id { get; private set; }
	public Guid user_id { get; private set; }
	public short type { get; private set; }
	public Guid reference_id { get; private set; }
	public short status { get; private set; }
	public string payload_json { get; private set; }
	public DateTime created_at { get; private set; }
	public DateTime? status_changed_at { get; private set; }

	public NotificationDao() { }

	public static NotificationDao FromEntity(Notification entity) => new()
	{
		id = entity.Id,
		trip_id = entity.TripId,
		user_id = entity.UserId,
		type = (short)entity.Type,
		reference_id = entity.ReferenceId,
		status = (short)entity.Status,
		payload_json = entity.PayloadJson,
		created_at = entity.CreatedAt,
		status_changed_at = entity.StatusChangedAt
	};

	public Notification Export() => new(
		id,
		trip_id,
		user_id,
		(NotificationType)type,
		reference_id,
		(NotificationStatus)status,
		payload_json,
		created_at,
		status_changed_at
	);
}
