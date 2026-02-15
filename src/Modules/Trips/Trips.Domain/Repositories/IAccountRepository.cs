using Trips.Domain.Entities.User.Account;

namespace Trips.Domain.Repositories;

public interface IAccountRepository
{
	public Task<Account> FindById(Guid id);
	public Task<Account> FindUniqueByEmail(string email);
	public Task<Account> FindUniqueByRefreshToken(string refreshToken);
	public Task Insert(Account account);
	public Task Update(Account account);
}
