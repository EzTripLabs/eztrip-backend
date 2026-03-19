using System.Data;
using System.Transactions;
using Shared.Kernel.Settings;
using Trips.Domain.Entities.User.Account;
using Trips.Domain.Repositories;

namespace Trips.Domain.Services.User.Auth;

public class AccountActionTokenService
{
	private readonly IUnitOfWork unitOfWork;
	private readonly TokenService tokenService;
	private readonly AuthFlowSettings authFlowSettings;

	public AccountActionTokenService(
		IUnitOfWork unitOfWork,
		TokenService tokenService,
		AppSettings appSettings
	)
	{
		this.unitOfWork = unitOfWork;
		this.tokenService = tokenService;

		authFlowSettings = appSettings.AuthFlowSettings;
	}

	public async Task<string> IssueEmailVerificationToken(Guid accountId, IDbTransaction transaction)
	{
		var unitOfWorkTx = unitOfWork.WithTransaction(transaction);

		await unitOfWorkTx.AccountActionTokenRepository
			.RevokePendingTokens(accountId, AccountActionTokenType.EmailVerification);

		var tokenPayload = tokenService.GenerateActionToken(
			TimeSpan.FromHours(authFlowSettings.EmailVerificationExpirationHours)
		);

		var token = AccountActionToken.Create(
			accountId,
			tokenService.ComputeSha256Hash(tokenPayload.token),
			AccountActionTokenType.EmailVerification,
			tokenPayload.expiresAt
		);

		await unitOfWorkTx.AccountActionTokenRepository.Insert(token);

		return tokenPayload.token;
	}

	public async Task<string> IssuePasswordResetToken(Guid accountId, IDbTransaction transaction)
	{
		var unitOfWorkTx = unitOfWork.WithTransaction(transaction);

		await unitOfWorkTx.AccountActionTokenRepository
			.RevokePendingTokens(accountId, AccountActionTokenType.PasswordReset);

		var tokenPayload = tokenService.GenerateActionToken(
			TimeSpan.FromMinutes(authFlowSettings.PasswordResetExpirationMinutes)
		);

		var token = AccountActionToken.Create(
			accountId,
			tokenService.ComputeSha256Hash(tokenPayload.token),
			AccountActionTokenType.PasswordReset,
			tokenPayload.expiresAt
		);

		await unitOfWorkTx.AccountActionTokenRepository.Insert(token);

		return tokenPayload.token;
	}

	public Task<AccountActionToken?> FindAvailableToken(string token, string type)
	{
		var tokenHash = tokenService.ComputeSha256Hash(token);

		return unitOfWork.AccountActionTokenRepository.FindAvailableByTokenHash(tokenHash, type);
	}
}
