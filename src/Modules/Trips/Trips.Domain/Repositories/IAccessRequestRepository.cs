using Trips.Domain.Aggregates.Trip.Invitation;
using Trips.Domain.Entities.Trip.Invitation;

namespace Trips.Domain.Repositories;

public interface IAccessRequestRepository
{
	public Task Insert(AccessRequest accessRequest);
	public Task Update(AccessRequest accessRequest);
	public Task<AccessRequest> FindById(Guid accessRequestId);
	public Task<AccessRequestSummary> FindSummaryById(Guid accessRequestId);
	public Task<IEnumerable<AccessRequestSummary>> FindAllSummariesByTripId(Guid tripId);
	public Task<Guid> AlreadyExist(Guid tripId, Guid userId);
}
