namespace EzTrip.Api.RealTime.Hubs.User.Messages.Expense;

public sealed record ExpenseCreatedMessage(Guid TripId, Guid ExpenseId);
