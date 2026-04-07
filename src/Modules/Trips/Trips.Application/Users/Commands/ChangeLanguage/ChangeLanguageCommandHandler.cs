using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using Microsoft.Extensions.Logging;
using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;
using Trips.Domain.Repositories;

namespace Trips.Application.Users.Commands.ChangeLanguage;

public class ChangeLanguageCommandHandler : CommandHandler<ChangeLanguageCommand>
{
	public ChangeLanguageCommandHandler(ILogger logger, IUnitOfWork unitOfWork, IMediator mediator)
		: base(logger, unitOfWork, mediator) { }

	public override async Task<Result> Handle(ChangeLanguageCommand request, CancellationToken cancellationToken)
	{
		var user = await UnitOfWork.UserRepository.FindById(request.UserId);

		if (user is null || !user.Active)
			return Result.Failure("User not found");

		user.ChangeLanguage(request.Language);

		await UnitOfWork.UserRepository.Update(user);

		return Result.Success();
	}
}
