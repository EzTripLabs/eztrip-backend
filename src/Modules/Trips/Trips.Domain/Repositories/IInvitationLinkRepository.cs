using Trips.Domain.Entities.Trip.Invitations;

namespace Trips.Domain.Repositories;

public interface IInvitationLinkRepository
{
	public Task Insert(InvitationLink invitationLink);
	public Task Update(InvitationLink invitationLink);
	public Task<InvitationLink> FindById(Guid invitationLinkId);
	public Task<InvitationLink> FindByTokenHash(string tokenHash);
	public Task<InvitationLink> FindActiveByTripIdAndUserId(Guid tripId, Guid userId);
}
