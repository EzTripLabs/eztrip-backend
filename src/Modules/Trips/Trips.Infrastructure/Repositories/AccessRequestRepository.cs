using System.Data;
using Dapper;
using Dapper.Contrib.Extensions;
using Trips.Domain.Entities.Trip.Invitation;
using Trips.Domain.Repositories;

namespace Trips.Infrastructure.Repositories;

public class AccessRequestRepository : IAccessRequestRepository
{
	private readonly IDbConnection connection;
	private readonly IDbTransaction transaction;

	public AccessRequestRepository(IDbConnection connection, IDbTransaction transaction = null)
	{
		this.connection = connection;
		this.transaction = transaction;
	}

	public async Task Insert(AccessRequest accessRequest)
	{
		var dao = AccessRequestDao.FromEntity(accessRequest);

		await connection.InsertAsync(dao, transaction).ConfigureAwait(false);
	}

	public async Task Update(AccessRequest accessRequest)
	{
		var dao = AccessRequestDao.FromEntity(accessRequest);

		await connection.UpdateAsync(dao, transaction).ConfigureAwait(false);
	}

	public async Task<bool> AlreadyExist(Guid tripId, Guid invitationLinkId, Guid userId)
	{
		var sql = @"
			SELECT 1 FROM access_requests ar
			WHERE
				ar.trip_id = @tripId
				AND ar.invitation_link_id = @invitationLinkId
				AND ar.requester_id = @userId
		";

		var result = await connection.ExecuteScalarAsync<bool>(
			sql,
			new
			{
				tripId,
				invitationLinkId,
				userId,
			},
			transaction
		).ConfigureAwait(false);

		return result;
	}
}

[Table("access_requests")]
public class AccessRequestDao
{
	[ExplicitKey]
	public Guid id { get; private set; }
	public Guid trip_id { get; private set; }
	public Guid invitation_link_id { get; private set; }
	public Guid requester_id { get; private set; }
	public DateTime requested_at { get; private set; }
	public AccessRequestStatus status { get; private set; }
	public Guid? reviewed_by { get; private set; }
	public DateTime? reviewed_at { get; private set; }

	public AccessRequestDao() { }

	public static AccessRequestDao FromEntity(AccessRequest entity) => new()
	{
		id = entity.Id,
		trip_id = entity.TripId,
		invitation_link_id = entity.InvitationLinkId,
		requester_id = entity.RequesterId,
		requested_at = entity.RequestedAt,
		status = entity.Status,
		reviewed_by = entity.ReviewedBy,
		reviewed_at = entity.ReviewedAt,
	};

	public AccessRequest Export() => new(
		id,
		trip_id,
		invitation_link_id,
		requester_id,
		requested_at,
		status,
		reviewed_by,
		reviewed_at
	);
}
