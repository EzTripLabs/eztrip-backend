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
	public IExpenseRepository ExpenseRepository { get; }
	public IInvitationLinkRepository InvitationLinkRepository { get; }
	public IAccessRequestRepository AccessRequestRepository { get; }
	public INotificationRepository NotificationRepository { get; }
	public IPackingListRepository PackingListRepository { get; }

	public IStorageRepository StorageRepository { get; }

	public IEventRepository EventRepository { get; }
	public IEventParticipantRepository EventParticipantRepository { get; }
}
