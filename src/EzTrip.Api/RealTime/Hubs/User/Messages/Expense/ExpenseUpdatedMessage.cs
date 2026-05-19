using EzTrip.Api.Dtos.Expenses;

namespace EzTrip.Api.RealTime.Hubs.User.Messages.Expense;

public sealed record ExpenseUpdatedMessage(Guid TripId, ExpenseDto Expense);
