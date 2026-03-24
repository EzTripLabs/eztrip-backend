using Trips.Application.Trips.Queries.GetEventsByTripId;

namespace EzTrip.Api.Dtos.Trips;

public class GetEventsResponse
{
	public IEnumerable<EventItemResponse> Items { get; }

	public GetEventsResponse(IEnumerable<EventWithParticipants> events)
	{
		Items = events.Select(e => new EventItemResponse(e));
	}
}

public class EventItemResponse
{
	public Guid Id { get; }
	public DateTime Date { get; }
	public string Name { get; }
	public string? Address { get; }
	public string? Description { get; }
	public string? AvgCost { get; }
	public IEnumerable<Guid> ParticipantIds { get; }

	public EventItemResponse(EventWithParticipants ewp)
	{
		Id = ewp.Event.Id;
		Date = ewp.Event.Date;
		Name = ewp.Event.Name;
		Address = ewp.Event.Address;
		Description = ewp.Event.Description;
		AvgCost = ewp.Event.AvgCost;
		ParticipantIds = ewp.ParticipantIds;
	}
}
