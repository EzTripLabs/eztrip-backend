using MediatR;
using Microsoft.Extensions.Logging;
using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;
using Trips.Domain.Repositories;
using Trips.Domain.Services.User.Auth;

namespace Trips.Application.Auth.Commands.LoginCommand;

public sealed class LoginCommandHandler : CommandHandler<LoginCommand, LoginCommandResponse>
{
	private readonly TokenService tokenService;
	private readonly AccountSessionService accountSessionService;

	public LoginCommandHandler(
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

	public override async Task<Result<LoginCommandResponse>> Handle(LoginCommand request, CancellationToken cancellationToken)
	{
		var account = await UnitOfWork.AccountRepository.FindUniqueByEmail(request.Email);

		if (account is null || !account.Active)
			return "Invalid credentials.";

		var user = await UnitOfWork.UserRepository.FindByAccountId(account.Id);

		if (user is null || !user.Active)
			return "Invalid credentials.";

		if (!account.IsEmailVerified())
			return "Email not verified.";

		if (!account.HasLocalPassword())
			return "This account uses Google sign-in. Please continue with Google.";

		var isValid = PasswordHasher.Verify(request.Password, account.PasswordHash!);

		if (!isValid)
			return "Invalid credentials.";

		var accessToken = tokenService.GenerateAccessToken(user, account);

		var refreshToken = await accountSessionService.CreateSession(account.Id);

		Logger.LogInformation("User logged in for account {AccountId}", account.Id);

		return Result<LoginCommandResponse>.Success(new LoginCommandResponse(accessToken, refreshToken, user));
	}
}
