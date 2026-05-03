namespace EzTrip.Api.RealTime.Hubs.User.Messages.Expense;

public sealed record ExpenseDeletedMessage(Guid ExpenseId, Guid TripId);
