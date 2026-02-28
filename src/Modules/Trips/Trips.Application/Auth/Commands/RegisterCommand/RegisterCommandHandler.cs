using MediatR;
using Microsoft.Extensions.Logging;
using Trips.Application.Abstractions;
using Trips.Domain.Entities.User;
using Trips.Domain.Entities.User.Account;
using Trips.Domain.Repositories;

namespace Trips.Application.Auth.Commands.RegisterCommand;

public class RegisterCommandHandler : CommandHandler<RegisterCommand, Guid>
{
	public RegisterCommandHandler(ILogger logger, IUnitOfWork unitOfWork, IMediator mediator)
		: base(logger, unitOfWork, mediator) { }

	public override async Task<Result<Guid>> Handle(RegisterCommand request, CancellationToken cancellationToken)
	{
		var accountWithSameEmail = await UnitOfWork.AccountRepository.FindUniqueByEmail(request.Email).ConfigureAwait(false);

		if (accountWithSameEmail is not null)
			return "An account with that email already exists";

		var user = User.Create(request.Name, request.Language);

		var passwordhash = BCrypt.Net.BCrypt.HashPassword(request.Password);

		var account = Account.Create(user.Id, request.Email, passwordhash);

		using (var transaction = UnitOfWork.StartTransaction())
		{
			try
			{
				var unitOfWorkTx = UnitOfWork.WithTransaction(transaction);

				await unitOfWorkTx.UserRepository.Insert(user);
				await unitOfWorkTx.AccountRepository.Insert(account);

				transaction.Commit();
			}
			catch (Exception ex)
			{
				transaction.Rollback();
				Logger.LogError(ex, "Failed to register user and account for email {Email}", request.Email);
				throw;
			}
		}

		DomainEvents.AddRange(user.GetDomainEvents());

		await DispatchDomainEventsAsync(cancellationToken).ConfigureAwait(false);

		return Result<Guid>.Success(user.Id);
	}
}
