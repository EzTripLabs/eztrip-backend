using MediatR;
using Microsoft.Extensions.Logging;
using Trips.Application.Abstractions;
using Trips.Domain.Repositories;

namespace Trips.Application.Expenses.Commands.UpdateExpense;

public class UpdateExpenseCommandHandler : CommandHandler<UpdateExpenseCommand>
{
	public UpdateExpenseCommandHandler(ILogger logger, IUnitOfWork unitOfWork, IMediator mediator)
		: base(logger, unitOfWork, mediator) { }

	public async override Task<Result> Handle(UpdateExpenseCommand request, CancellationToken cancellationToken)
	{
		if (request.TotalAmount <= 0)
			return "Amount must be greater than zero";

		var expense = await UnitOfWork.ExpenseRepository.FindById(request.ExpenseId).ConfigureAwait(false);

		if (expense is null)
			return "Expense not found";

		if (expense.TripId != request.TripId)
			return "Expense does not belong to this trip";

		expense.Update(
			request.Title,
			request.Description,
			request.Category,
			request.TotalAmount,
			request.Currency,
			request.PaidByUserId,
			request.ParticipantIds
		);

		await UnitOfWork.ExpenseRepository.Update(expense).ConfigureAwait(false);

		return Result.Success();
	}
}
