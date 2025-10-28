using Microsoft.Extensions.Logging;
using Trips.Application.Abstractions;
using Trips.Domain.Entities.Account;
using Trips.Domain.Entities.User;
using Trips.Domain.Repositories;

namespace Trips.Application.Auth.Commands.RegisterCommand;

public class RegisterCommandHandler : ICommandHandler<RegisterCommand, Response<Guid>>
{
	private readonly ILogger logger;
	private readonly IUnitOfWork unitOfWork;
	public RegisterCommandHandler(ILogger<RegisterCommandHandler> logger, IUnitOfWork unitOfWork)
	{
		this.logger = logger;
		this.unitOfWork = unitOfWork;
	}

	public async Task<Response<Guid>> Handle(RegisterCommand request, CancellationToken cancellationToken)
	{
		var accountWithSameEmail = await unitOfWork.AccountRepository.FindUniqueByEmail(request.Email).ConfigureAwait(false);

		if (accountWithSameEmail is not null)
			return Response.Failure("An account with that email already exists");

		var user = User.Create(request.Name);

		var passwordhash = BCrypt.Net.BCrypt.HashPassword(request.Password);

		var account = Account.Create(user.Id, request.Email, passwordhash);

		using (var transaction = unitOfWork.StartTransaction())
		{
			try
			{
				await unitOfWork.UserRepository.Insert(user);
				await unitOfWork.AccountRepository.Insert(account);

				transaction.Commit();
			}
			catch (Exception ex)
			{
				transaction.Rollback();
				logger.LogError(ex, "Failed to register user and account for email {Email}", request.Email);
				throw;
			}
		}

		return Response<Guid>.Success(user.Id);
	}
}
