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
	public DateTime StartAt { get; }
	public DateTime? EndAt { get; }
	public string Name { get; }
	public string? Address { get; }
	public string? Description { get; }
	public Guid? CreatedBy { get; }
	public string? LocationDetails { get; }
	public IEnumerable<Guid> ParticipantIds { get; }

	public EventItemResponse(EventWithParticipants ewp)
	{
		Id = ewp.Event.Id;
		StartAt = ewp.Event.StartAt;
		EndAt = ewp.Event.EndAt;
		Name = ewp.Event.Name;
		Address = ewp.Event.Address;
		Description = ewp.Event.Description;
		CreatedBy = ewp.Event.CreatedBy;
		LocationDetails = ewp.Event.LocationDetails;
		ParticipantIds = ewp.ParticipantIds;
	}
}
