using MediatR;
using Microsoft.Extensions.Logging;
using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;
using Trips.Domain.Entities.User;
using Trips.Domain.Entities.User.Account;
using Trips.Domain.Entities.User.ExternalIdentity;
using Trips.Domain.Repositories;
using Trips.Domain.Services.User.Auth;

namespace Trips.Application.Auth.Commands.LoginWithGoogleCommand;

public sealed class LoginWithGoogleCommandHandler : CommandHandler<LoginWithGoogleCommand, LoginWithGoogleCommandResponse>
{
	private readonly TokenService tokenService;
	private readonly AccountSessionService accountSessionService;

	public LoginWithGoogleCommandHandler(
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

	public override async Task<Result<LoginWithGoogleCommandResponse>> Handle(LoginWithGoogleCommand request, CancellationToken cancellationToken)
	{
		var externalIdentity = await UnitOfWork.ExternalIdentityRepository
			.FindByProviderAndSubject("google", request.Subject);

		Account? account;
		User? user;

		if (externalIdentity is not null)
		{
			user = await UnitOfWork.UserRepository.FindById(externalIdentity.UserId);

			account = await UnitOfWork.AccountRepository.FindByUserId(externalIdentity.UserId);

			if (user is null || !user.Active || account is null || !account.Active)
				return "Unable to authenticate with Google.";
		}
		else
		{
			account = await UnitOfWork.AccountRepository.FindUniqueByEmail(request.Email);

			if (account is not null)
				return "An account with this email already exists. Please sign in with your password first.";

			user = User.Create(request.Name, request.Language);
			account = Account.Create(user.Id, request.Email, passwordHash: null, isEmailVerified: true);
			externalIdentity = ExternalIdentity.Create(user.Id, "google", request.Subject, request.Email);

			using (var transaction = UnitOfWork.StartTransaction())
			{
				try
				{
					var unitOfWorkTx = UnitOfWork.WithTransaction(transaction);

					await unitOfWorkTx.UserRepository.Insert(user);
					await unitOfWorkTx.AccountRepository.Insert(account);
					await unitOfWorkTx.ExternalIdentityRepository.Insert(externalIdentity);

					transaction.Commit();
				}
				catch (Exception ex)
				{
					transaction.Rollback();
					Logger.LogError(ex, "Failed to create Google account for email {Email}", request.Email);
					throw;
				}
			}

			DomainEvents.AddRange(user.GetDomainEvents());
			await DispatchDomainEventsAsync(cancellationToken);
		}

		var accessToken = tokenService.GenerateAccessToken(user, account);
		var refreshToken = await accountSessionService.CreateSession(account.Id);

		Logger.LogInformation("User authenticated with Google for account {AccountId}", account.Id);

		return Result<LoginWithGoogleCommandResponse>.Success(
			new LoginWithGoogleCommandResponse(accessToken, refreshToken, user)
		);
	}
}
