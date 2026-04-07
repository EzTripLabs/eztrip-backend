using Trips.Domain.Entities.User.ExternalIdentity;

namespace Trips.Domain.Repositories;

public interface IExternalIdentityRepository
{
	public Task<ExternalIdentity?> FindByProviderAndSubject(string provider, string providerSubject);
	public Task<ExternalIdentity?> FindByUserId(Guid userId);
	public Task Insert(ExternalIdentity externalIdentity);
}
