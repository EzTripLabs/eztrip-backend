using MediatR;
using Microsoft.Extensions.Logging;
using Trips.Application.Abstractions;
using Trips.Domain.Repositories;

namespace Trips.Application.Auth.Commands.LogoutCommand;

public class LogoutCommandHandler : CommandHandler<LogoutCommand>
{
	public LogoutCommandHandler(ILogger logger, IUnitOfWork unitOfWork, IMediator mediator)
		: base(logger, unitOfWork, mediator) { }

	public override async Task<Result> Handle(LogoutCommand request, CancellationToken cancellationToken)
	{
		var account = await UnitOfWork.AccountRepository.FindUniqueByRefreshToken(request.RefreshToken).ConfigureAwait(false);

		if (account is null)
			return "Invalid refresh token";

		account.ClearRefreshToken();

		await UnitOfWork.AccountRepository.Update(account).ConfigureAwait(false);

		return Result.Success();
	}
}
