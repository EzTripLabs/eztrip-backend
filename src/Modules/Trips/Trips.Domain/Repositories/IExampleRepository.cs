using Trips.Domain.Entities;

namespace Trips.Domain.Repositories;

public interface IExampleRepository
{
	public Task<ExampleEntitie> Get(Guid id);
	public Task<ExampleEntitie> Save(ExampleEntitie entitie);
}
