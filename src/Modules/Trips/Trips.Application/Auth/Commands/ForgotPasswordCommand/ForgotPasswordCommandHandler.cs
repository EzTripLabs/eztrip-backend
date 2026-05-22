using MediatR;
using Microsoft.Extensions.Logging;
using Shared.Kernel.Abstractions;
using Shared.Kernel.Email.Contracts;
using Trips.Application.Abstractions;
using Trips.Domain.Repositories;
using Trips.Domain.Services.User.Auth;

namespace Trips.Application.Auth.Commands.ForgotPasswordCommand;

public sealed class ForgotPasswordCommandHandler : CommandHandler<ForgotPasswordCommand>
{
	private readonly AccountActionTokenService accountActionTokenService;
	private readonly AuthEmailMessageFactory authEmailMessageFactory;
	private readonly IEmailQueue emailQueue;

	public ForgotPasswordCommandHandler(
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

	public override async Task<Result> Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
	{
		var account = await UnitOfWork.AccountRepository.FindUniqueByEmail(request.Email);

		if (account is null || !account.Active)
			return Result.Success();

		var user = await UnitOfWork.UserRepository.FindById(account.UserId);

		string token = null;

		using (var transaction = UnitOfWork.StartTransaction())
		{
			try
			{
				token = await accountActionTokenService.IssuePasswordResetToken(
					account.Id,
					transaction
				);

				transaction.Commit();
			}
			catch (Exception ex)
			{
				transaction.Rollback();
				Logger.LogError(ex, "Failed to send password reset email for account {AccountId}", account.Id);
				throw;
			}
		}

		var message = await authEmailMessageFactory.CreatePasswordResetMessageAsync(
			account.Email,
			token,
			user.Name,
			user?.Language ?? "ptBR"
		);

		await emailQueue.EnqueueAsync(message, cancellationToken: cancellationToken);

		Logger.LogInformation("Password reset requested for account {AccountId}", account.Id);

		return Result.Success();
	}
}
