using EzTrip.Api.Dtos.Expenses;

namespace EzTrip.Api.RealTime.Hubs.User.Messages.Expense;

public sealed record ExpenseCreatedMessage(Guid TripId, ExpenseDto Expense);
