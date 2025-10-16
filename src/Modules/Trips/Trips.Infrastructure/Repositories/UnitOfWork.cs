using System.Data;
using Trips.Domain.Repositories;

namespace Trips.Infrastructure.Repositories;

public class UnitOfWork(IDbConnection connection, IDbTransaction transaction = null) : IUnitOfWork
{
	private readonly IDbConnection connection = connection;
	private readonly IDbTransaction transaction = transaction;

	public IDbConnection GetConnection() => connection;

	public IDbTransaction StartTransaction()
	{
		connection.Open();
		return connection.BeginTransaction();
	}

	public IUnitOfWork WithTransaction(IDbTransaction transaction) => new UnitOfWork(connection, transaction);

	public IExampleRepository ExampleRepository => new ExampleRepository(connection, transaction);
}
