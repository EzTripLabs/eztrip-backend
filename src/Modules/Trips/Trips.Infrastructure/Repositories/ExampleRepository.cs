using Trips.Domain.Entities;
using Trips.Domain.Repositories;

namespace Trips.Infrastructure.Repositories;

public class ExampleRepository : IExampleRepository
{
	public Task<ExampleEntitie> Get(Guid id)
	{
		throw new NotImplementedException();
	}

	public Task<ExampleEntitie> Save(ExampleEntitie entitie)
	{
		throw new NotImplementedException();
	}
}
