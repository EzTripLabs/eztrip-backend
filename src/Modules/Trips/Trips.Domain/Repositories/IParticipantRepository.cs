using Trips.Domain.Aggregates.Trip.Participant;
using Trips.Domain.Entities.Trip.Participant;
using Trips.Domain.Entities.Trip.Permissions;

namespace Trips.Domain.Repositories;

public interface IParticipantRepository
{
	public Task Insert(Participant participant);
	public Task Update(Participant participant);
	public Task<Participant> FindByTripIdAndUserId(Guid tripId, Guid userId);
	public Task<IEnumerable<ParticipantSummary>> FindSummariesByTripsIds(IEnumerable<Guid> tripsIds);

	#region Permissions

	public Task UpsertPermissions(ParticipantPermissions participantPermission);
	public Task<bool> HasPermission(Guid tripId, Guid userId, string module);

	#endregion
}
