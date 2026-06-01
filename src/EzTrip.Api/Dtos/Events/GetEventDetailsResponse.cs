using Trips.Application.Events.Queries.GetEventDetails;
using Trips.Domain.Aggregates.Trip.Event;

namespace EzTrip.Api.Dtos.Events;

public sealed record GetEventDetailsResponse(
	EventSummary Event,
	IEnumerable<EventExpenseSummaryDto> Expenses
)
{
	public static GetEventDetailsResponse FromResult(EventDetailsResult result) => new(
		Event: result.Event,
		Expenses: result.Expenses.Select(EventExpenseSummaryDto.FromEntity)
	);
}
