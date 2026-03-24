namespace Trips.Domain.Repositories;

public interface IEventParticipantRepository
{
	Task BulkInsert(Guid eventId, IEnumerable<Guid> userIds);
	Task Delete(Guid eventId, Guid userId);
	Task DeleteByEventId(Guid eventId);
	Task<IEnumerable<Guid>> FindUserIdsByEventId(Guid eventId);
}
