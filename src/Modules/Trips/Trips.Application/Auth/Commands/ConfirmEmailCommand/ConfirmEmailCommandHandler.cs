using MediatR;
using Microsoft.Extensions.Logging;
using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;
using Trips.Domain.Entities.User.Account;
using Trips.Domain.Repositories;
using Trips.Domain.Services.User.Auth;

namespace Trips.Application.Auth.Commands.ConfirmEmailCommand;

public sealed class ConfirmEmailCommandHandler : CommandHandler<ConfirmEmailCommand>
{
	private readonly AccountActionTokenService accountActionTokenService;

	public ConfirmEmailCommandHandler(
		ILogger logger,
		IUnitOfWork unitOfWork,
		IMediator mediator,
		AccountActionTokenService accountActionTokenService
	) : base(logger, unitOfWork, mediator)
	{
		this.accountActionTokenService = accountActionTokenService;
	}

	public override async Task<Result> Handle(ConfirmEmailCommand request, CancellationToken cancellationToken)
	{
		var actionToken = await accountActionTokenService
			.FindAvailableToken(request.Token, AccountActionTokenType.EmailVerification);

		if (actionToken is null || actionToken.ExpiresAt <= DateTime.UtcNow)
			return "Invalid or expired verification token.";

		var account = await UnitOfWork.AccountRepository.FindById(actionToken.AccountId);

		if (account is null || !account.Active)
			return "Invalid or expired verification token.";

		account.MarkEmailAsVerified();

		actionToken.MarkAsUsed();

		using (var transaction = UnitOfWork.StartTransaction())
		{
			try
			{
				var unitOfWorkTx = UnitOfWork.WithTransaction(transaction);

				await unitOfWorkTx.AccountRepository.Update(account);

				await unitOfWorkTx.AccountActionTokenRepository.Update(actionToken);

				transaction.Commit();
			}
			catch (Exception ex)
			{
				transaction.Rollback();
				Logger.LogError(ex, "Failed to confirm email verification for account {AccountId}", account.Id);
				throw;
			}
		}

		Logger.LogInformation("Email verified for account {AccountId}", account.Id);

		return Result.Success();
	}
}
