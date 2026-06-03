using MediatR;
using Microsoft.Extensions.Logging;
using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;
using Trips.Domain.Events.Trip.Expense;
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

		var requester = await UnitOfWork.ParticipantRepository
			.FindByTripIdAndUserId(request.TripId, request.RequesterUserId);

		if (requester is null || requester.Active is false)
			return "Participant not found";

		var canDelete = requester.IsAdmin || expense.PaidByUserId == request.RequesterUserId;

		if (!canDelete)
			return "Only the owner or an admin can delete this expense";

		var involvedUserIds = expense.GetInvolvedUserIds().ToList();

		await UnitOfWork.ExpenseRepository.Delete(request.ExpenseId).ConfigureAwait(false);

		DomainEvents.Add(new ExpenseDeletedDomainEvent(request.ExpenseId, request.TripId, involvedUserIds.AsReadOnly()));
		await DispatchDomainEventsAsync(cancellationToken).ConfigureAwait(false);

		return Result.Success();
	}
}
