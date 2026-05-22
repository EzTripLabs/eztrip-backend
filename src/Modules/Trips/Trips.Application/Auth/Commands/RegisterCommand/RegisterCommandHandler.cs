using MediatR;
using Microsoft.Extensions.Logging;
using Shared.Kernel.Abstractions;
using Shared.Kernel.Email.Contracts;
using Trips.Application.Abstractions;
using Trips.Domain.Entities.User;
using Trips.Domain.Entities.User.Account;
using Trips.Domain.Repositories;
using Trips.Domain.Services.User.Auth;

namespace Trips.Application.Auth.Commands.RegisterCommand;

public sealed class RegisterCommandHandler : CommandHandler<RegisterCommand, Guid>
{
	private readonly AccountActionTokenService accountActionTokenService;
	private readonly AuthEmailMessageFactory authEmailMessageFactory;
	private readonly IEmailQueue emailQueue;

	public RegisterCommandHandler(
		ILogger logger,
		IUnitOfWork unitOfWork,
		IMediator mediator,
		AccountActionTokenService accountActionTokenService,
		AuthEmailMessageFactory authEmailMessageFactory,
		IEmailQueue emailQueue
	) : base(logger, unitOfWork, mediator)
	{
		this.accountActionTokenService = accountActionTokenService;
		this.authEmailMessageFactory = authEmailMessageFactory;
		this.emailQueue = emailQueue;
	}

	public override async Task<Result<Guid>> Handle(RegisterCommand request, CancellationToken cancellationToken)
	{
		var accountWithSameEmail = await UnitOfWork.AccountRepository.FindUniqueByEmail(request.Email);

		if (accountWithSameEmail is not null)
			return "An account with that email already exists.";

		var user = User.Create(request.Name, request.Language);
		var passwordhash = PasswordHasher.Hash(request.Password);
		var account = Account.Create(user.Id, request.Email, passwordhash);

		string verificationToken = null;

		using (var transaction = UnitOfWork.StartTransaction())
		{
			try
			{
				var unitOfWorkTx = UnitOfWork.WithTransaction(transaction);

				await unitOfWorkTx.UserRepository.Insert(user);
				await unitOfWorkTx.AccountRepository.Insert(account);

				verificationToken = await accountActionTokenService.IssueEmailVerificationToken(
					account.Id,
					transaction
				);

				transaction.Commit();
			}
			catch (Exception ex)
			{
				transaction.Rollback();
				Logger.LogError(ex, "Failed to register user and account for email {Email}", request.Email);
				throw;
			}
		}

		DomainEvents.AddRange(user.GetDomainEvents());

		await DispatchDomainEventsAsync(cancellationToken);

		var message = await authEmailMessageFactory.CreateEmailVerificationMessageAsync(
			account.Email,
			verificationToken,
			request.AfterVerifyEmailRedirectToPath,
			user.Name,
			user.Language
		);

		await emailQueue.EnqueueAsync(message, cancellationToken: cancellationToken);

		Logger.LogInformation(
			message: "User registered with unverified email for account {AccountId}",
			account.Id
		);

		return Result<Guid>.Success(user.Id);
	}
}
