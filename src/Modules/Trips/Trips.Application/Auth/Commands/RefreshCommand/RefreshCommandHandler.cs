using MediatR;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;
using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;
using Trips.Domain.Entities.User.Account;
using Trips.Domain.Repositories;
using Trips.Domain.Services.User.Auth;

namespace Trips.Application.Auth.Commands.RefreshCommand;

public sealed class RefreshCommandHandler : CommandHandler<RefreshCommand, RefreshCommandResponse>
{
	private readonly TokenService tokenService;
	private readonly AccountSessionService accountSessionService;

	public RefreshCommandHandler(
		ILogger logger,
		IUnitOfWork unitOfWork,
		IMediator mediator,
		TokenService tokenService,
		AccountSessionService accountSessionService
	) : base(logger, unitOfWork, mediator)
	{
		this.tokenService = tokenService;
		this.accountSessionService = accountSessionService;
	}

	public override async Task<Result<RefreshCommandResponse>> Handle(RefreshCommand request, CancellationToken cancellationToken)
	{
		var session = await accountSessionService.FindAvailableSession(request.RefreshToken);

		if (session is null)
			return "Invalid refresh token.";

		if (session.ExpiresAt <= DateTime.UtcNow)
			return "Refresh token expired.";

		var account = await UnitOfWork.AccountRepository.FindById(session.AccountId);

		if (account is null || !account.Active)
			return "Invalid refresh token.";

		var user = await UnitOfWork.UserRepository.FindByAccountId(account.Id);

		if (user is null || !user.Active)
			return "Invalid refresh token.";

		var accessToken = tokenService.GenerateAccessToken(user, account);

		(AccountSession session, string refreshToken)? rotatedSession = null;

		using (var transaction = UnitOfWork.StartTransaction())
		{
			try
			{
				rotatedSession = await accountSessionService.RotateSession(request.RefreshToken, transaction);

				transaction.Commit();
			}
			catch (Exception ex)
			{
				transaction.Rollback();
				Logger.LogError(ex, "Failed to send password reset email for account {AccountId}", account.Id);
				throw;
			}
		}

		if (rotatedSession is null)
			return "Invalid refresh token";

		return Result<RefreshCommandResponse>.Success(new RefreshCommandResponse(accessToken, rotatedSession.Value.refreshToken, user));
	}
}
