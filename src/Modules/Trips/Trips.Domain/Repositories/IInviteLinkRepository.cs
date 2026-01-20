using System;
using System.Collections.Generic;
using System.Text;
using Trips.Domain.Entities.Trip.Invites;

namespace Trips.Domain.Repositories;

public interface IInviteLinkRepository
{
	public Task Insert(InviteLink inviteLink);
	public Task Update(InviteLink inviteLink);
	public Task<InviteLink> FindById(Guid inviteLinkId);
	public Task<InviteLink> FindByTokenHash(string tokenHash);

}
