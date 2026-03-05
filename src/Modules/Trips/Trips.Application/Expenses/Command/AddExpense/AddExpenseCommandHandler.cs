using MediatR;
using Microsoft.Extensions.Logging;
using Trips.Application.Abstractions;
using Trips.Domain.Entities.Trip.Expense;
using Trips.Domain.Repositories;

namespace Trips.Application.Expenses.Command.AddExpense;

public class AddExpenseCommandHandler : CommandHandler<AddExpenseCommand, Guid>
{
    public AddExpenseCommandHandler(ILogger logger, IUnitOfWork unitOfWork, IMediator mediator)
        : base(logger, unitOfWork, mediator) { }

    public async override Task<Result<Guid>> Handle(AddExpenseCommand request, CancellationToken cancellationToken)
    {
        var isParticipant = await UnitOfWork.ParticipantRepository.IsParticipant(request.TripId, request.PaidByUserId).ConfigureAwait(false);

        if (!isParticipant)
            return "Payer is not a participant of the trip";

        var tripUsers = await UnitOfWork.ParticipantRepository.FindAllUsersIdsByTripId(request.TripId).ConfigureAwait(false);

        var unknown = request.ParticipantIds?.Where(p => !tripUsers.Contains(p)).ToList();

        if (unknown is not null && unknown.Count > 0)
            return "One or more participants are not part of the trip";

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

        await UnitOfWork.ExpenseRepository.Add(expense).ConfigureAwait(false);

        if (DomainEvents.Count > 0)
            await DispatchDomainEventsAsync(cancellationToken).ConfigureAwait(false);

        return Result<Guid>.Success(expense.Id);
    }
}
