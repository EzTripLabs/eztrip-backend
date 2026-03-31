using MediatR;
using Microsoft.Extensions.Logging;
using Shared.Kernel.Abstractions;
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

		if (request.Description?.Length > 200)
			return "Description must not exceed 200 characters";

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
			expense.PaidByUserId,
			request.ParticipantIds
		);

		using (var transaction = UnitOfWork.StartTransaction())
		{
			try
			{
				var unitOfWorkTx = UnitOfWork.WithTransaction(transaction);

				await unitOfWorkTx.ExpenseRepository.Update(expense).ConfigureAwait(false);

				transaction.Commit();
			}
			catch (Exception ex)
			{
				transaction.Rollback();

				Logger.LogError(
					ex,
					"Failed to update expense. Expense {ExpenseId}, Trip {TripId}",
					request.ExpenseId,
					request.TripId
				);

				throw;
			}
		}

		await DispatchDomainEventsAsync(cancellationToken).ConfigureAwait(false);

		return Result.Success();
	}
}
