using MediatR;
using Microsoft.Extensions.Logging;
using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;
using Trips.Domain.Entities.Trip.Expense;
using Trips.Domain.Repositories;

namespace Trips.Application.Expenses.Commands.AddExpense;

public class AddExpenseCommandHandler : CommandHandler<AddExpenseCommand, Guid>
{
	public AddExpenseCommandHandler(ILogger logger, IUnitOfWork unitOfWork, IMediator mediator)
		: base(logger, unitOfWork, mediator) { }

	public async override Task<Result<Guid>> Handle(AddExpenseCommand request, CancellationToken cancellationToken)
	{
		if (request.TotalAmount <= 0)
			return "Amount must be greater than zero";

		if (request.Description?.Length > 200)
			return "Description must not exceed 200 characters";

		var tripUsersIds = await UnitOfWork.ParticipantRepository.FindAllUsersIdsByTripId(request.TripId).ConfigureAwait(false);

		var hasAnyUnknownUser = request.ParticipantIds.Any(p => !tripUsersIds.Contains(p));

		if (hasAnyUnknownUser)
			return "One or more participants are not part of the trip";

		var expense = Expense.Create(
			request.TripId,
			request.Title,
			request.Description,
			request.Category,
			request.TotalAmount,
			request.Currency,
			request.PaidByUserId,
			request.ParticipantIds,
			request.IsPrivate,
			request.EventId
		);

		using (var transaction = UnitOfWork.StartTransaction())
		{
			try
			{
				var unitOfWorkTx = UnitOfWork.WithTransaction(transaction);

				await unitOfWorkTx.ExpenseRepository.Insert(expense).ConfigureAwait(false);

				transaction.Commit();
			}
			catch (Exception ex)
			{
				transaction.Rollback();

				Logger.LogError(
					ex,
					"Failed to create expense. Trip {TripId}, User {UserId}",
					request.TripId,
					request.PaidByUserId
				);

				throw;
			}
		}

		DomainEvents.AddRange(expense.GetDomainEvents());
		await DispatchDomainEventsAsync(cancellationToken).ConfigureAwait(false);

		return Result<Guid>.Success(expense.Id);
	}
}
