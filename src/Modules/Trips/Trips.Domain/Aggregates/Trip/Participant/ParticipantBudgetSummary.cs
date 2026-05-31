namespace Trips.Domain.Aggregates.Trip.Participant;

public record ParticipantBudgetSummary(
	decimal Amount,
	string Currency,
	decimal Used,
	decimal Remaining,
	decimal UsedPercent
)
{
	public static ParticipantBudgetSummary Create(decimal amount, string currency, decimal used)
	{
		var remaining = Math.Max(amount - used, 0m);
		var usedPercent = amount > 0 ? Math.Min(used / amount * 100m, 100m) : 0m;

		return new ParticipantBudgetSummary(amount, currency, used, remaining, usedPercent);
	}
}
