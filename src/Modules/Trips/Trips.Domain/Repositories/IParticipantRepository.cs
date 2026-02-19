using Trips.Domain.Aggregates.Trip.Participant;
using Trips.Domain.Entities.Trip.Participant;
using Trips.Domain.Entities.Trip.Permissions;
using Trips.Domain.ValueObjects;

namespace Trips.Domain.Repositories;

public interface IParticipantRepository
{
	public Task Insert(Participant participant);
	public Task Update(Participant participant);
	public Task<Participant> FindByTripIdAndUserId(Guid tripId, Guid userId);
	public Task<ParticipantSummary> FindSummaryByTripIdAndUserId(Guid tripId, Guid userId);
	public Task<IEnumerable<ParticipantSummary>> FindSummariesByTripsIds(IEnumerable<Guid> tripsIds);
	public Task<IEnumerable<Guid>> FindAllUsersIdsByTripId(Guid tripId);
	public Task<IEnumerable<Guid>> FindAllTripsIdsByUserId(Guid userId);
	public Task<bool> IsParticipant(Guid tripId, Guid userId);

	#region Permissions

	public Task UpsertPermissions(ParticipantPermissions participantPermission);
	public Task<bool> HasPermission(Guid tripId, Guid userId, string module);
	public Task<IEnumerable<Permission>> FindPermissions(Guid tripId, Guid userId);
	public Task<IEnumerable<Guid>> FindUsersIdsByTripIdAndPermission(Guid tripId, string module);

	#endregion
}
