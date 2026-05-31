using Trips.Domain.Aggregates.Trip.Event;
using Trips.Domain.Entities.Trip.Expense;

namespace Trips.Application.Events.Queries.GetEventDetails;

public record EventDetailsResult(EventSummary Event, IEnumerable<Expense> Expenses);
