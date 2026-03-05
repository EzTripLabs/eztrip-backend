using MediatR;
using Microsoft.Extensions.Logging;
using Trips.Application.Abstractions;
using Trips.Domain.Repositories;

namespace Trips.Application.Expenses.Command.DeleteExpense;

public class DeleteExpenseCommandHandler : CommandHandler<DeleteExpenseCommand>
{
    public DeleteExpenseCommandHandler(ILogger logger, IUnitOfWork unitOfWork, IMediator mediator)
        : base(logger, unitOfWork, mediator) { }

    public async override Task<Result> Handle(DeleteExpenseCommand request, CancellationToken cancellationToken)
    {
        await UnitOfWork.ExpenseRepository.DeleteExpense(request.ExpenseId).ConfigureAwait(false);

        return Result.Success();
    }
}
