using Trips.Domain.Entities.Trip.Invitation;

namespace Trips.Domain.Repositories;

public interface IAccessRequestRepository
{
	public Task Insert(AccessRequest accessRequest);
	public Task Update(AccessRequest accessRequest);
	public Task<bool> AlreadyExist(Guid tripId, Guid invitationLinkId, Guid userId);
}
