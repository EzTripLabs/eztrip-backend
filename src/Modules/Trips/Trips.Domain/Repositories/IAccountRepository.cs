using Trips.Domain.Entities.User.Account;

namespace Trips.Domain.Repositories;

public interface IAccountRepository
{
	public Task<Account> FindById(Guid id);
	public Task<Account> FindByUserId(Guid userId);
	public Task<Account> FindUniqueByEmail(string email);
	public Task Insert(Account account);
	public Task Update(Account account);
}
