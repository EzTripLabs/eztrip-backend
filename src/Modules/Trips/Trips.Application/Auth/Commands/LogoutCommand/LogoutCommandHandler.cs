using Trips.Application.Abstractions;
using Trips.Domain.Repositories;

namespace Trips.Application.Auth.Commands.LogoutCommand;

public class LogoutCommandHandler : ICommandHandler<LogoutCommand, Result>
{
	private readonly IUnitOfWork unitOfWork;

	public LogoutCommandHandler(IUnitOfWork unitOfWork) => this.unitOfWork = unitOfWork;

	public async Task<Result> Handle(LogoutCommand request, CancellationToken cancellationToken)
	{
		var account = await unitOfWork.AccountRepository.FindUniqueByRefreshToken(request.RefreshToken).ConfigureAwait(false);

		if (account is null)
			return "Invalid refresh token";

		account.ClearRefreshToken();

		await unitOfWork.AccountRepository.Update(account).ConfigureAwait(false);

		return Result.Success();
	}
}
