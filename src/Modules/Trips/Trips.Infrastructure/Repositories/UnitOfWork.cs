using System.Data;
using Trips.Domain.Repositories;

namespace Trips.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
	private readonly IDbConnection connection;
	private IDbTransaction transaction;

	public UnitOfWork(IDbConnection connection, IDbTransaction transaction = null)
	{
		this.connection = connection;
		this.transaction = transaction;
	}

	public IDbConnection GetConnection() => connection;

	public IDbTransaction StartTransaction()
	{
		if (connection.State != ConnectionState.Open)
			connection.Open();

		transaction = connection.BeginTransaction();

		return transaction;
	}

	public IUnitOfWork WithTransaction(IDbTransaction transaction) => new UnitOfWork(connection, transaction);

	public IUserRepository UserRepository => new UserRepository(connection, transaction);
	public IAccountRepository AccountRepository => new AccountRepository(connection, transaction);
	public ITripRepository TripRepository => new TripRepository(connection, transaction);
	public IParticipantRepository ParticipantRepository => new ParticipantRepository(connection, transaction);
}
