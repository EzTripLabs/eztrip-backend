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

	public async Task Update(Notification notification)
	{
		var dao = NotificationDao.FromEntity(notification);

		var sql = @"
			UPDATE notifications
			SET
				trip_id = @trip_id,
				user_id = @user_id,
				type = @type,
				reference_id = @reference_id,
				status = @status,
				payload_json = @payload_json::jsonb,
				status_changed_at = @status_changed_at
			WHERE id = @id;
		";

		await connection.ExecuteAsync(
			sql,
			dao,
			transaction
		).ConfigureAwait(false);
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

	public async Task MarkAllAsRead(Guid userId)
	{
		var sql = $@"
			UPDATE notifications
			SET status = @readStatus
			WHERE user_id = @userId;
		";

		await connection.ExecuteAsync(
			sql,
			param: new { userId, readStatus = NotificationStatus.Read },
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

	public async Task<(IEnumerable<NotificationDto> Notifications, int UnreadCount)> FindByUserIdAndTripId(
		Guid userId,
		Guid tripId,
		int page,
		int pageSize,
		NotificationStatus? status = null
	)
	{
		var offset = (page - 1) * pageSize;
		var statusCondition = status is not null
			? "AND n.status = @status"
			: "AND n.status != @resolvedStatus";

		var sql = $@"
			SELECT
				n.id,
				n.reference_id,
				n.type,
				n.status,
				n.payload_json,
				n.created_at
			FROM notifications n
			WHERE
				n.user_id = @userId
				AND n.trip_id = @tripId
				{statusCondition}
			ORDER BY n.created_at DESC
			OFFSET @offset ROWS
			FETCH NEXT @pageSize ROWS ONLY;

			SELECT COUNT(1)
			FROM notifications n
			WHERE
				n.user_id = @userId
				AND n.trip_id = @tripId
				AND n.status = @unreadStatus;
		";

		using var multi = await connection.QueryMultipleAsync(
			sql,
			new
			{
				userId,
				tripId,
				status,
				offset,
				pageSize,
				resolvedStatus = NotificationStatus.Resolved,
				unreadStatus = NotificationStatus.Unread
			},
			transaction
		).ConfigureAwait(false);

		var notifications = (await multi.ReadAsync<NotificationDao>())
			.Select(x => new NotificationDto(
				x.id,
				x.reference_id,
				x.type,
				x.status,
				x.payload_json,
				x.created_at
			))
			.ToList();

		var unreadCount = await multi.ReadFirstAsync<int>();

		return (notifications, unreadCount);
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
	public NotificationType type { get; private set; }
	public Guid reference_id { get; private set; }
	public NotificationStatus status { get; private set; }
	public string payload_json { get; private set; }
	public DateTime created_at { get; private set; }
	public DateTime? status_changed_at { get; private set; }

	public NotificationDao() { }

	public static NotificationDao FromEntity(Notification entity) => new()
	{
		id = entity.Id,
		trip_id = entity.TripId,
		user_id = entity.UserId,
		type = entity.Type,
		reference_id = entity.ReferenceId,
		status = entity.Status,
		payload_json = entity.PayloadJson,
		created_at = entity.CreatedAt,
		status_changed_at = entity.StatusChangedAt
	};

	public Notification Export() => new(
		id,
		trip_id,
		user_id,
		type,
		reference_id,
		status,
		payload_json,
		created_at,
		status_changed_at
	);
}
