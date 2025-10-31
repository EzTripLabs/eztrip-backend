using Trips.Application.Abstractions;
using Trips.Application.Auth.Services;
using Trips.Domain.Repositories;

namespace Trips.Application.Auth.Commands.RefreshCommand;

public class RefreshCommandHandler : ICommandHandler<RefreshCommand, Result<RefreshCommandResponse>>
{
	private readonly IUnitOfWork unitOfWork;
	private readonly TokenService tokenService;

	public RefreshCommandHandler(IUnitOfWork unitOfWork, TokenService tokenService)
	{
		this.unitOfWork = unitOfWork;
		this.tokenService = tokenService;
	}

	public async Task<Result<RefreshCommandResponse>> Handle(RefreshCommand request, CancellationToken cancellationToken)
	{
		var account = await unitOfWork.AccountRepository.FindUniqueByRefreshToken(request.RefreshToken).ConfigureAwait(false);

		if (account is null || !account.Active)
			return "Invalid refresh token";

		if (account.RefreshTokenExpiresAt < DateTime.UtcNow)
			return "Refresh token expired";

		var user = await unitOfWork.UserRepository.FindByAccountId(account.Id).ConfigureAwait(false);

		if (user is null || !user.Active)
			return "Invalid refresh token";

		var accessToken = tokenService.GenerateAccessToken(user, account);
		var refreshToken = tokenService.GenerateRefreshToken();

		account.UpdateRefreshToken(refreshToken.token, refreshToken.expiresAt);

		await unitOfWork.AccountRepository.Update(account).ConfigureAwait(false);

		return Result<RefreshCommandResponse>.Success(new RefreshCommandResponse(accessToken,refreshToken.token,user));
	}
}
