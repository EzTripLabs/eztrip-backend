using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Trips.Application.Abstractions;
using Trips.Domain.Entities.Trip.Expense;
using Trips.Domain.Repositories;

namespace Trips.Application.Expenses.Queries.GetExpenses;

public class GetExpensesQueryHandler : IQueryHandler<GetExpensesQuery, IEnumerable<Expense>>
{
    private readonly IUnitOfWork unitOfWork;

    public GetExpensesQueryHandler(IUnitOfWork unitOfWork)
    {
        this.unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<Expense>> Handle(GetExpensesQuery request, CancellationToken cancellationToken)
    {
        return await unitOfWork.ExpenseRepository.GetExpensesByTripId(request.TripId).ConfigureAwait(false);
    }
}
