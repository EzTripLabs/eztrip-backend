using MediatR;
using Microsoft.Extensions.Logging;
using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;
using Trips.Domain.Repositories;

namespace Trips.Application.Expenses.Commands.DeleteExpense;

public class DeleteExpenseCommandHandler : CommandHandler<DeleteExpenseCommand>
{
	public DeleteExpenseCommandHandler(ILogger logger, IUnitOfWork unitOfWork, IMediator mediator)
		: base(logger, unitOfWork, mediator) { }

	public async override Task<Result> Handle(DeleteExpenseCommand request, CancellationToken cancellationToken)
	{
		var expense = await UnitOfWork.ExpenseRepository.FindById(request.ExpenseId).ConfigureAwait(false);

		if (expense is null)
			return "Expense not found";

		if (expense.TripId != request.TripId)
			return "Expense does not belong to this trip";

		await UnitOfWork.ExpenseRepository.Delete(request.ExpenseId).ConfigureAwait(false);

		return Result.Success();
	}
}
