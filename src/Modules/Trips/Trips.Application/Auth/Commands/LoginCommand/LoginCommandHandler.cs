using MediatR;
using Microsoft.Extensions.Logging;
using Trips.Application.Abstractions;
using Trips.Application.Auth.Services;
using Trips.Domain.Repositories;

namespace Trips.Application.Auth.Commands.LoginCommand;

public class LoginCommandHandler : CommandHandler<LoginCommand, LoginCommandResponse>
{
	private readonly TokenService tokenService;

	public LoginCommandHandler(ILogger logger, IUnitOfWork unitOfWork, IMediator mediator, TokenService tokenService)
		: base(logger, unitOfWork, mediator)
	{
		this.tokenService = tokenService;
	}

	public override async Task<Result<LoginCommandResponse>> Handle(LoginCommand request, CancellationToken cancellationToken)
	{
		var account = await UnitOfWork.AccountRepository.FindUniqueByEmail(request.Email).ConfigureAwait(false);

		if (account is null || !account.Active)
			return "Invalid credentials";

		var user = await UnitOfWork.UserRepository.FindByAccountId(account.Id).ConfigureAwait(false);

		if (user is null || !user.Active)
			return "Invalid credentials";

		if (BCrypt.Net.BCrypt.Verify(request.Password, account.PasswordHash) == false)
			return "Invalid credentials";

		var accessToken = tokenService.GenerateAccessToken(user, account);
		var refreshToken = tokenService.GenerateRefreshToken();

		account.UpdateRefreshToken(refreshToken.token, refreshToken.expiresAt);

		await UnitOfWork.AccountRepository.Update(account).ConfigureAwait(false);

		return Result<LoginCommandResponse>.Success(new LoginCommandResponse(accessToken, refreshToken.token, user));
	}
}
