using MediatR;
using Microsoft.Extensions.Logging;
using Trips.Application.Abstractions;
using Trips.Domain.Repositories;

namespace Trips.Application.Expenses.Command.UpdateExpense;

public class UpdateExpenseCommandHandler : CommandHandler<UpdateExpenseCommand>
{
    public UpdateExpenseCommandHandler(ILogger logger, IUnitOfWork unitOfWork, IMediator mediator)
        : base(logger, unitOfWork, mediator) { }

    public async override Task<Result> Handle(UpdateExpenseCommand request, CancellationToken cancellationToken)
    {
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
            request.PaidByUserId
        );

        await UnitOfWork.ExpenseRepository.UpdateExpense(expense).ConfigureAwait(false);

        return Result.Success();
    }
}
