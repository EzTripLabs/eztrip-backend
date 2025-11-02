using MediatR;
using Microsoft.Extensions.Logging;
using Trips.Application.Abstractions;
using Trips.Application.Auth.Services;
using Trips.Domain.Repositories;

namespace Trips.Application.Auth.Commands.RefreshCommand;

public class RefreshCommandHandler : CommandHandler<RefreshCommand, RefreshCommandResponse>
{
	private readonly TokenService tokenService;

	public RefreshCommandHandler(ILogger logger, IUnitOfWork unitOfWork, IMediator mediator, TokenService tokenService)
		: base(logger, unitOfWork, mediator)
	{
		this.tokenService = tokenService;
	}

	public override async Task<Result<RefreshCommandResponse>> Handle(RefreshCommand request, CancellationToken cancellationToken)
	{
		var account = await UnitOfWork.AccountRepository.FindUniqueByRefreshToken(request.RefreshToken).ConfigureAwait(false);

		if (account is null || !account.Active)
			return "Invalid refresh token";

		if (account.RefreshTokenExpiresAt < DateTime.UtcNow)
			return "Refresh token expired";

		var user = await UnitOfWork.UserRepository.FindByAccountId(account.Id).ConfigureAwait(false);

		if (user is null || !user.Active)
			return "Invalid refresh token";

		var accessToken = tokenService.GenerateAccessToken(user, account);
		var refreshToken = tokenService.GenerateRefreshToken();

		account.UpdateRefreshToken(refreshToken.token, refreshToken.expiresAt);

		await UnitOfWork.AccountRepository.Update(account).ConfigureAwait(false);

		return Result<RefreshCommandResponse>.Success(new RefreshCommandResponse(accessToken,refreshToken.token,user));
	}
}
