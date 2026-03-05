using Microsoft.Extensions.Logging;
using Trips.Application.Abstractions;
using Trips.Domain.Entities.Trip.Expense;
using Trips.Domain.Repositories;

namespace Trips.Application.Expenses.Command.AddExpense;

public class AddExpenseCommandHandler : CommandHandler<AddExpenseCommand>
{
    public AddExpenseCommandHandler(ILogger logger, IUnitOfWork unitOfWork, MediatR.IMediator mediator)
        : base(logger, unitOfWork, mediator) { }

    public async override Task<Result> Handle(AddExpenseCommand request, CancellationToken cancellationToken)
    {
        // verify payer is participant
        var isParticipant = await UnitOfWork.ParticipantRepository.IsParticipant(request.TripId, request.PaidByUserId).ConfigureAwait(false);

        if (!isParticipant)
            return "Payer is not a participant of the trip";

        // verify all participant ids exist in trip
        var tripUsers = await UnitOfWork.ParticipantRepository.FindAllUsersIdsByTripId(request.TripId).ConfigureAwait(false);

        var unknown = request.ParticipantIds?.Where(p => !tripUsers.Contains(p)).ToList();

        if (unknown is not null && unknown.Count > 0)
            return "One or more participants are not part of the trip";

        // create expense entity
        var expense = Expense.Create(
            request.TripId,
            request.Title,
            request.Description,
            request.Category,
            request.TotalAmount,
            request.Currency,
            request.PaidByUserId,
            request.ParticipantIds
        );

        using (var transaction = UnitOfWork.StartTransaction())
        {
            try
            {
                var unitOfWorkTx = UnitOfWork.WithTransaction(transaction);

                await unitOfWorkTx.ExpenseRepository.Add(expense).ConfigureAwait(false);

                transaction.Commit();
            }
            catch (Exception ex)
            {
                try { transaction.Rollback(); } catch { }

                Logger.LogError(ex, "Failed to add an expense");

                return Result.Failure(new Error("Failed to add an expense"));
            }
        }

        // dispatch domain events if any
        if (DomainEvents.Count > 0)
            await DispatchDomainEventsAsync(cancellationToken).ConfigureAwait(false);

        return Result.Success();
    }
}
