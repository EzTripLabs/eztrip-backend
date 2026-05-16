using MediatR;
using Microsoft.Extensions.Logging;
using Shared.Kernel.Abstractions;
using Shared.Kernel.Email.Contracts;
using Trips.Application.Abstractions;
using Trips.Domain.Repositories;
using Trips.Domain.Services.User.Auth;

namespace Trips.Application.Auth.Commands.ResendVerificationEmailCommand;

public sealed class ResendVerificationEmailCommandHandler : CommandHandler<ResendVerificationEmailCommand>
{
	private readonly AccountActionTokenService accountActionTokenService;
	private readonly AuthEmailMessageFactory authEmailMessageFactory;
	private readonly IEmailQueue emailQueue;

	public ResendVerificationEmailCommandHandler(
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

	public override async Task<Result> Handle(ResendVerificationEmailCommand request, CancellationToken cancellationToken)
	{
		var account = await UnitOfWork.AccountRepository.FindUniqueByEmail(request.Email);

		if (account is null || !account.Active || account.IsEmailVerified())
			return Result.Success();

		var user = await UnitOfWork.UserRepository.FindById(account.UserId);

		if (user is null)
			return Result.Success();

		string verificationToken = null;

		using (var transaction = UnitOfWork.StartTransaction())
		{
			try
			{
				verificationToken = await accountActionTokenService.IssueEmailVerificationToken(
					account.Id,
					transaction
				);

				transaction.Commit();
			}
			catch (Exception ex)
			{
				transaction.Rollback();
				Logger.LogError(ex, "Failed to resend verification email for account {AccountId}", account.Id);
				throw;
			}
		}

		var message = await authEmailMessageFactory.CreateEmailVerificationResendMessageAsync(
			account.Email,
			verificationToken,
			request.AfterVerifyEmailRedirectToPath,
			user.Name,
			user.Language
		);

		await emailQueue.EnqueueAsync(message, cancellationToken: cancellationToken);

		Logger.LogInformation("Verification email resent for account {AccountId}", account.Id);

		return Result.Success();
	}
}
