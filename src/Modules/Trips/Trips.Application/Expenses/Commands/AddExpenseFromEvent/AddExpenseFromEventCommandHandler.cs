using MediatR;
using Microsoft.Extensions.Logging;
using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;
using Trips.Domain.Entities.Trip.Expense;
using Trips.Domain.Repositories;

namespace Trips.Application.Expenses.Commands.AddExpenseFromEvent;

public class AddExpenseFromEventCommandHandler : CommandHandler<AddExpenseFromEventCommand, Guid>
{
	public AddExpenseFromEventCommandHandler(ILogger logger, IUnitOfWork unitOfWork, IMediator mediator)
		: base(logger, unitOfWork, mediator) { }

	public async override Task<Result<Guid>> Handle(AddExpenseFromEventCommand request, CancellationToken cancellationToken)
	{
		if (request.TotalAmount <= 0)
			return "Amount must be greater than zero";

		if (request.Description?.Length > 200)
			return "Description must not exceed 200 characters";

		var tripEvent = await UnitOfWork.EventRepository.FindById(request.EventId).ConfigureAwait(false);

		if (tripEvent is null)
			return "Event not found";

		if (tripEvent.TripId != request.TripId)
			return "Event does not belong to this trip";

		var participantIds = (await UnitOfWork.EventParticipantRepository
			.FindUserIdsByEventId(request.EventId)
			.ConfigureAwait(false))
			.ToList();

		if (participantIds.Count == 0)
			return "Event must have at least one participant";

		var tripUsersIds = await UnitOfWork.ParticipantRepository
			.FindAllUsersIdsByTripId(request.TripId)
			.ConfigureAwait(false);

		var hasAnyUnknownUser = participantIds.Any(p => !tripUsersIds.Contains(p));

		if (hasAnyUnknownUser)
			return "One or more event participants are not active participants of the trip";

		var expense = Expense.Create(
			request.TripId,
			string.IsNullOrWhiteSpace(request.Title) ? tripEvent.Name : request.Title,
			string.IsNullOrWhiteSpace(request.Description) ? tripEvent.Description : request.Description,
			request.Category,
			request.TotalAmount,
			request.Currency,
			request.PaidByUserId,
			participantIds,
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
					"Failed to create expense from event. Trip {TripId}, Event {EventId}, User {UserId}",
					request.TripId,
					request.EventId,
					request.PaidByUserId
				);

				throw;
			}
		}

		await DispatchDomainEventsAsync(cancellationToken).ConfigureAwait(false);

		return Result<Guid>.Success(expense.Id);
	}
}
