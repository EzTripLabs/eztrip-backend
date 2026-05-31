using Trips.Domain.Entities.Trip.Invitation;

namespace Trips.Domain.Repositories;

public interface IEmailInvitationRepository
{
    public Task Insert(EmailInvitation invitation);
    public Task Update(EmailInvitation invitation);
    public Task<EmailInvitation?> FindByTokenHash(string tokenHash);
    public Task<EmailInvitation?> FindById(Guid id);
    public Task<EmailInvitation?> FindPendingByEmailAndTrip(string email, Guid tripId);
    public Task<IReadOnlyList<EmailInvitation>> FindPendingByTripId(Guid tripId);
    public Task<int> CountPendingByEmailAndTrip(string email, Guid tripId);
}
