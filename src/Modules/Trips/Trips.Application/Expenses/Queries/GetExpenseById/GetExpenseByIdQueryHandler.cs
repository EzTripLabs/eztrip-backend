using Trips.Application.Abstractions;
using Trips.Domain.Entities.Trip.Expense;
using Trips.Domain.Repositories;

namespace Trips.Application.Expenses.Queries.GetExpenseById;

public class GetExpenseByIdQueryHandler : IQueryHandler<GetExpenseByIdQuery, Expense?>
{
	private readonly IUnitOfWork unitOfWork;

	public GetExpenseByIdQueryHandler(IUnitOfWork unitOfWork) => this.unitOfWork = unitOfWork;

	public async Task<Expense?> Handle(GetExpenseByIdQuery request, CancellationToken cancellationToken)
	{
		var expense = await unitOfWork.ExpenseRepository.FindById(request.ExpenseId).ConfigureAwait(false);

		if (expense is null || expense.TripId != request.TripId)
			return null;

		if (expense.IsPrivate
			&& expense.PaidByUserId != request.RequesterUserId
			&& !expense.Assignments.Any(a => a.UserId == request.RequesterUserId))
			return null;

		return expense;
	}
}
