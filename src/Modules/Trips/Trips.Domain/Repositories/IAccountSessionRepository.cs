using Trips.Domain.Entities.User.Account;

namespace Trips.Domain.Repositories;

public interface IAccountSessionRepository
{
	public Task<AccountSession?> FindAvailableByRefreshTokenHash(string refreshTokenHash);
	public Task Insert(AccountSession session);
	public Task Update(AccountSession session);
	public Task RevokeAllByAccountId(Guid accountId);
}
