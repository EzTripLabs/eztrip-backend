using System.Data;
using Trips.Domain.Entities.User.Account;
using Trips.Domain.Repositories;

namespace Trips.Domain.Services.User.Auth;

public class AccountSessionService
{
	private readonly IUnitOfWork unitOfWork;
	private readonly TokenService tokenService;

	public AccountSessionService(IUnitOfWork unitOfWork, TokenService tokenService)
	{
		this.unitOfWork = unitOfWork;
		this.tokenService = tokenService;
	}

	public async Task<string> CreateSession(Guid accountId, IDbTransaction? transaction = null)
	{
		var (token, expiresAt) = tokenService.GenerateRefreshToken();

		var session = AccountSession.Create(
			accountId,
			tokenService.ComputeSha256Hash(token),
			expiresAt
		);

		await unitOfWork.WithTransaction(transaction).AccountSessionRepository.Insert(session);

		return token;
	}

	public async Task<(AccountSession session, string refreshToken)?> RotateSession(
		string refreshToken,
		IDbTransaction transaction
	)
	{
		var currentSession = await FindAvailableSession(refreshToken, transaction);

		if (currentSession is null)
			return null;

		currentSession.Revoke();

		await unitOfWork.WithTransaction(transaction).AccountSessionRepository.Update(currentSession);

		var newRefreshToken = await CreateSession(currentSession.AccountId, transaction);

		var newSession = await FindAvailableSession(newRefreshToken, transaction);

		return newSession is null
			? null
			: (newSession, newRefreshToken);
	}

	public Task<AccountSession?> FindAvailableSession(string refreshToken, IDbTransaction? transaction = null)
	{
		var refreshTokenHash = tokenService.ComputeSha256Hash(refreshToken);

		return unitOfWork.WithTransaction(transaction)
			.AccountSessionRepository.FindAvailableByRefreshTokenHash(refreshTokenHash);
	}

	public Task RevokeAll(Guid accountId, IDbTransaction transaction)
		=> unitOfWork.WithTransaction(transaction).AccountSessionRepository.RevokeAllByAccountId(accountId);
}
