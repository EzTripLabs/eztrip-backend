using MediatR;
using Microsoft.Extensions.Logging;
using Shared.Kernel.Abstractions;
using Shared.Kernel.Contracts.Email;
using Trips.Application.Abstractions;
using Trips.Domain.Repositories;
using Trips.Domain.Services.User.Auth;

namespace Trips.Application.Auth.Commands.ResendVerificationEmailCommand;

public sealed class ResendVerificationEmailCommandHandler : CommandHandler<ResendVerificationEmailCommand>
{
	private readonly AccountActionTokenService accountActionTokenService;
	private readonly AuthEmailMessageFactory authEmailMessageFactory;
	private readonly IEmailSender emailSender;

	public ResendVerificationEmailCommandHandler(
		ILogger logger,
		IUnitOfWork unitOfWork,
		IMediator mediator,
		AccountActionTokenService accountActionTokenService,
		AuthEmailMessageFactory authEmailMessageFactory,
		IEmailSender emailSender
	) : base(logger, unitOfWork, mediator)
	{
		this.accountActionTokenService = accountActionTokenService;
		this.authEmailMessageFactory = authEmailMessageFactory;
		this.emailSender = emailSender;
	}

	public override async Task<Result> Handle(ResendVerificationEmailCommand request, CancellationToken cancellationToken)
	{
		var account = await UnitOfWork.AccountRepository.FindUniqueByEmail(request.Email);

		if (account is null || !account.Active || account.IsEmailVerified())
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

		var message = authEmailMessageFactory.CreateEmailVerificationMessage(
			account.Email,
			verificationToken,
			request.AfterVerifyEmailRedirectToPath
		);

		await emailSender.SendAsync(message, cancellationToken);

		Logger.LogInformation("Verification email resent for account {AccountId}", account.Id);

		return Result.Success();
	}
}
