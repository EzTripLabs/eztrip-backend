using System.Data;
using Trips.Domain.Entities;
using Trips.Domain.Repositories;

namespace Trips.Infrastructure.Repositories;

public class ExampleRepository(IDbConnection connection, IDbTransaction transaction = null) : IExampleRepository
{
	private readonly IDbConnection connection = connection;
	private readonly IDbTransaction transaction = transaction;

	public Task<ExampleEntitie> Get(Guid id)
	{
		throw new NotImplementedException();
	}

	public Task<ExampleEntitie> Save(ExampleEntitie entitie)
	{
		throw new NotImplementedException();
	}
}
