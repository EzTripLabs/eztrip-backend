using System.Data;
using Amazon.S3;
using Microsoft.Extensions.Options;
using Trips.Domain.Repositories;
using Trips.Infrastructure.Storage;

namespace Trips.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
	private readonly IDbConnection connection;
	private IDbTransaction transaction;

	private readonly IAmazonS3 s3Client;
	private readonly StorageConfig storageConfig;

	public UnitOfWork(
		IDbConnection connection,
		IDbTransaction transaction = null,
		IAmazonS3 s3Client = null,
		IOptions<StorageConfig> storageConfig = null
	)
	{
		this.connection = connection;
		this.transaction = transaction;
		this.s3Client = s3Client;
		this.storageConfig = storageConfig.Value;
	}

	private UnitOfWork(
		IDbConnection connection,
		IDbTransaction transaction = null,
		IAmazonS3 s3Client = null,
		StorageConfig storageConfig = null
	)
	{
		this.connection = connection;
		this.transaction = transaction;
		this.s3Client = s3Client;
		this.storageConfig = storageConfig;
	}

	public IDbConnection GetConnection() => connection;

	public IDbTransaction StartTransaction()
	{
		if (connection.State != ConnectionState.Open)
			connection.Open();

		return connection.BeginTransaction();
	}

	public IUnitOfWork WithTransaction(IDbTransaction transaction)
		=> new UnitOfWork(connection, transaction, s3Client, storageConfig);

	public IUserRepository UserRepository => new UserRepository(connection, transaction);
	public IAccountRepository AccountRepository => new AccountRepository(connection, transaction);
	public IAccountSessionRepository AccountSessionRepository => new AccountSessionRepository(connection, transaction);
	public IAccountActionTokenRepository AccountActionTokenRepository => new AccountActionTokenRepository(connection, transaction);
	public IExternalIdentityRepository ExternalIdentityRepository => new ExternalIdentityRepository(connection, transaction);
	public ITripRepository TripRepository => new TripRepository(connection, transaction);
	public IParticipantRepository ParticipantRepository => new ParticipantRepository(connection, transaction);
	public IInvitationLinkRepository InvitationLinkRepository => new InvitationLinkRepository(connection, transaction);
	public IAccessRequestRepository AccessRequestRepository => new AccessRequestRepository(connection, transaction);
	public INotificationRepository NotificationRepository => new NotificationRepository(connection, transaction);
	public IExpenseRepository ExpenseRepository => new ExpenseRepository(connection, transaction);
	public IStorageRepository StorageRepository => new StorageRepository(s3Client, storageConfig);

	public IEventRepository EventRepository => new EventRepository(connection, transaction);
	public IEventParticipantRepository EventParticipantRepository => new EventParticipantRepository(connection, transaction);
	public IPackingListRepository PackingListRepository => new PackingListRepository(connection, transaction);
	public IEmailInvitationRepository EmailInvitationRepository => new EmailInvitationRepository(connection, transaction);
}
