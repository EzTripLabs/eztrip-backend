using Trips.Domain.Entities.User;

namespace Trips.Domain.Repositories;

public interface IUserRepository
{
	public Task<User> FindById(Guid id);
	public Task<User> FindByAccountId(Guid accountId);
	public Task Insert(User user);
	public Task Update(User user);
}
