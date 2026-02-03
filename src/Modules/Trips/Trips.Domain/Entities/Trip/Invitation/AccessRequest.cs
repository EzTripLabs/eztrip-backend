using Trips.Domain.Primitives;

namespace Trips.Domain.Entities.Trip.Invitation;

public enum AccessRequestStatus
{
	Pending = 1,
	Accepted = 2,
	Rejected = 3,
}

public class AccessRequest : Entity
{
	public Guid Id { get; private set; }
	public Guid TripId { get; private set; }
	public Guid InvitationLinkId { get; private set; }
	public Guid RequesterId { get; private set; }
	public DateTime RequestedAt { get; private set; }
	public AccessRequestStatus Status { get; private set; }
	public Guid? ReviewedBy { get; private set; }
	public DateTime? ReviewedAt { get; private set; }

	private AccessRequest() { }

	public static AccessRequest RequestAccess(
		InvitationLink invitationLink,
		Guid requesterId
	)
	{
		var accessRequest = new AccessRequest()
		{
			Id = Guid.NewGuid(),
			TripId = invitationLink.TripId,
			InvitationLinkId = invitationLink.Id,
			RequesterId = requesterId,
			RequestedAt = DateTime.UtcNow,
			Status = AccessRequestStatus.Pending,
			ReviewedBy = null,
			ReviewedAt = null,
		};

		return accessRequest;
	}
}
