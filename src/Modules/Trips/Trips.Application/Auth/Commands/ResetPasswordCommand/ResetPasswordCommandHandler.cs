using MediatR;
using Microsoft.Extensions.Logging;
using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;
using Trips.Domain.Entities.User.Account;
using Trips.Domain.Repositories;
using Trips.Domain.Services.User.Auth;

namespace Trips.Application.Auth.Commands.ResetPasswordCommand;

public sealed class ResetPasswordCommandHandler : CommandHandler<ResetPasswordCommand>
{
	private readonly AccountActionTokenService accountActionTokenService;
	private readonly AccountSessionService accountSessionService;

	public ResetPasswordCommandHandler(
		ILogger logger,
		IUnitOfWork unitOfWork,
		IMediator mediator,
		AccountActionTokenService accountActionTokenService,
		AccountSessionService accountSessionService
	) : base(logger, unitOfWork, mediator)
	{
		this.accountActionTokenService = accountActionTokenService;
		this.accountSessionService = accountSessionService;
	}

	public override async Task<Result> Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
	{
		var actionToken = await accountActionTokenService
			.FindAvailableToken(request.Token, AccountActionTokenType.PasswordReset);

		if (actionToken is null || actionToken.ExpiresAt <= DateTime.UtcNow)
			return "Invalid or expired password reset token.";

		var account = await UnitOfWork.AccountRepository.FindById(actionToken.AccountId);

		if (account is null || !account.Active)
			return "Invalid or expired password reset token.";

		account.UpdatePassword(PasswordHasher.Hash(request.NewPassword));

		actionToken.MarkAsUsed();

		using (var transaction = UnitOfWork.StartTransaction())
		{
			try
			{
				var unitOfWorkTx = UnitOfWork.WithTransaction(transaction);

				await unitOfWorkTx.AccountRepository.Update(account);

				await unitOfWorkTx.AccountActionTokenRepository.Update(actionToken);

				await unitOfWorkTx.AccountActionTokenRepository
					.RevokePendingTokens(account.Id, AccountActionTokenType.PasswordReset);

				await accountSessionService.RevokeAll(account.Id, transaction);

				transaction.Commit();
			}
			catch (Exception ex)
			{
				transaction.Rollback();
				Logger.LogError(ex, "Failed to reset password for account {AccountId}", account.Id);
				throw;
			}
		}

		Logger.LogInformation("Password reset completed for account {AccountId}", account.Id);

		return Result.Success();
	}
}
