using Trips.Domain.Primitives;

namespace Trips.Domain.Entities.User.ExternalIdentity;

public class ExternalIdentity : Entity
{
	public Guid Id { get; private set; }
	public Guid UserId { get; private set; }
	public string Provider { get; private set; }
	public string ProviderSubject { get; private set; }
	public string Email { get; private set; }
	public DateTime CreatedAt { get; private set; }

	private ExternalIdentity() { }

	public ExternalIdentity(
		Guid id,
		Guid userId,
		string provider,
		string providerSubject,
		string email,
		DateTime createdAt
	)
	{
		Id = id;
		UserId = userId;
		Provider = provider;
		ProviderSubject = providerSubject;
		Email = email;
		CreatedAt = createdAt;
	}

	public static ExternalIdentity Create(Guid userId, string provider, string providerSubject, string email) => new(
		id: Guid.CreateVersion7(),
		userId: userId,
		provider: provider,
		providerSubject: providerSubject,
		email: email,
		createdAt: DateTime.UtcNow
	);
}
