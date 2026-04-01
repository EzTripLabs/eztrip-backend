using Trips.Domain.Entities.User.Account;

namespace Trips.Domain.Repositories;

public interface IAccountActionTokenRepository
{
	public Task<AccountActionToken?> FindAvailableByTokenHash(string tokenHash, string type);
	public Task Insert(AccountActionToken token);
	public Task Update(AccountActionToken token);
	public Task RevokePendingTokens(Guid accountId, string type);
}
