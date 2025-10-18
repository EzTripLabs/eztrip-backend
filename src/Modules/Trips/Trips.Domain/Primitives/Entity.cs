namespace Trips.Domain.Primitives;

public abstract class Entity
{
	private readonly List<IDomainEvent> domainEvents = [];

	public ICollection<IDomainEvent> GetDomainEvents() => domainEvents;

	public void ClearDomainEvents() => domainEvents.Clear();

	protected void RaiseDomainEvent(IDomainEvent domainEvent)
	{
		domainEvents.Add(domainEvent);
	}
}
