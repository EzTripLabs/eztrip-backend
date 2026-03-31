using MediatR;
using Microsoft.Extensions.Logging;
using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;
using Trips.Domain.Repositories;
using Trips.Domain.Services.User.Auth;

namespace Trips.Application.Auth.Commands.LogoutCommand;

public sealed class LogoutCommandHandler : CommandHandler<LogoutCommand>
{
	private readonly AccountSessionService accountSessionService;

	public LogoutCommandHandler(
		ILogger logger,
		IUnitOfWork unitOfWork,
		IMediator mediator,
		AccountSessionService accountSessionService
	) : base(logger, unitOfWork, mediator)
	{
		this.accountSessionService = accountSessionService;
	}

	public override async Task<Result> Handle(LogoutCommand request, CancellationToken cancellationToken)
	{
		var session = await accountSessionService.FindAvailableSession(request.RefreshToken).ConfigureAwait(false);

		if (session is null)
			return "Invalid refresh token.";

		session.Revoke();

		await UnitOfWork.AccountSessionRepository.Update(session).ConfigureAwait(false);

		return Result.Success();
	}
}
