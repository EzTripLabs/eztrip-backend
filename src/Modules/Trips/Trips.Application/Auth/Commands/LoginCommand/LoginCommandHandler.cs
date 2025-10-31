using Trips.Application.Abstractions;
using Trips.Domain.Repositories;
using Trips.Application.Auth.Services;

namespace Trips.Application.Auth.Commands.LoginCommand;

public class LoginCommandHandler : ICommandHandler<LoginCommand, Result<LoginCommandResponse>>
{
	private readonly IUnitOfWork unitOfWork;
	private readonly TokenService tokenService;

	public LoginCommandHandler(IUnitOfWork unitOfWork, TokenService tokenService)
	{
		this.unitOfWork = unitOfWork;
		this.tokenService = tokenService;
	}

	public async Task<Result<LoginCommandResponse>> Handle(LoginCommand request, CancellationToken cancellationToken)
	{
		var account = await unitOfWork.AccountRepository.FindUniqueByEmail(request.Email).ConfigureAwait(false);

		if (account is null || !account.Active)
			return "Invalid credentials";

		var user = await unitOfWork.UserRepository.FindByAccountId(account.Id).ConfigureAwait(false);

		if (user is null || !user.Active)
			return "Invalid credentials";

		if (BCrypt.Net.BCrypt.Verify(request.Password, account.PasswordHash) == false)
			return "Invalid credentials";

		var accessToken = tokenService.GenerateAccessToken(user, account);
		var refreshToken = tokenService.GenerateRefreshToken();

		account.UpdateRefreshToken(refreshToken.token, refreshToken.expiresAt);

		await unitOfWork.AccountRepository.Update(account).ConfigureAwait(false);

		return Result<LoginCommandResponse>.Success(new LoginCommandResponse(accessToken, refreshToken.token, user));
	}
}
