using System.Data;

namespace Trips.Domain.Repositories;

public interface IUnitOfWork
{
	IDbConnection GetConnection();
	IDbTransaction StartTransaction();
	IUnitOfWork WithTransaction(IDbTransaction transaction = null);

	public IUserRepository UserRepository { get; }
	public IAccountRepository AccountRepository { get; }
	public ITripRepository TripRepository { get; }
	public IParticipantRepository ParticipantRepository { get; }
	public IInviteLinkRepository InviteLinkRepository { get; }


	public IStorageRepository StorageRepository { get; }
}
