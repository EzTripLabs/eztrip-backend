using Trips.Domain.Events.Trip.Invitation.AccessRequest;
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

	public AccessRequest(
		Guid id,
		Guid tripId,
		Guid invitationLinkId,
		Guid requesterId,
		DateTime requestedAt,
		AccessRequestStatus status,
		Guid? reviewedBy,
		DateTime? reviewedAt
	)
	{
		Id = id;
		TripId = tripId;
		InvitationLinkId = invitationLinkId;
		RequesterId = requesterId;
		RequestedAt = requestedAt;
		Status = status;
		ReviewedBy = reviewedBy;
		ReviewedAt = reviewedAt;
	}

	public static AccessRequest RequestAccess(
		InvitationLink invitationLink,
		Guid requesterId
	)
	{
		var accessRequest = new AccessRequest()
		{
			Id = Guid.CreateVersion7(),
			TripId = invitationLink.TripId,
			InvitationLinkId = invitationLink.Id,
			RequesterId = requesterId,
			RequestedAt = DateTime.UtcNow,
			Status = AccessRequestStatus.Pending,
			ReviewedBy = null,
			ReviewedAt = null,
		};

		accessRequest.RaiseDomainEvent(new AccessRequestedDomainEvent(
			accessRequest.Id,
			accessRequest.TripId,
			accessRequest.RequesterId
		));

		return accessRequest;
	}

	public void Accept(Guid ReviewerId)
	{
		if (Status is not AccessRequestStatus.Pending)
			throw new InvalidOperationException("Failed to accept access request. To accept an access request, it must be pending.");

		Status = AccessRequestStatus.Accepted;

		ReviewedBy = ReviewerId;
		ReviewedAt = DateTime.UtcNow;

		RaiseDomainEvent(new AccessRequestAcceptedDomainEvent(
			Id,
			TripId,
			RequesterId,
			ReviewerId
		));
	}

	public void Reject(Guid ReviewerId)
	{
		if (Status is not AccessRequestStatus.Pending)
			throw new InvalidOperationException("Failed to reject access request. To reject an access request, it must be pending.");

		Status = AccessRequestStatus.Rejected;

		ReviewedBy = ReviewerId;
		ReviewedAt = DateTime.UtcNow;

		RaiseDomainEvent(new AccessRequestRejectedDomainEvent(
			Id,
			TripId,
			RequesterId,
			ReviewerId
		));
	}
}
