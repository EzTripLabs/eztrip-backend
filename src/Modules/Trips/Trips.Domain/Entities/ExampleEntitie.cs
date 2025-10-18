using Trips.Domain.Events;
using Trips.Domain.Primitives;

namespace Trips.Domain.Entities;

public class ExampleEntitie : Entity
{
	public Guid Id;

	private ExampleEntitie() { }

	public static ExampleEntitie Create()
	{
		var createdExample = new ExampleEntitie
		{
			Id = Guid.NewGuid(),
		};

		createdExample.RaiseDomainEvent(
			new ExampleCreatedDomainEvent(createdExample.Id)
		);

		return createdExample;
	}
}
