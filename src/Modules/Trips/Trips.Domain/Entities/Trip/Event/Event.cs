using Trips.Domain.Primitives;
using Trips.Domain.Events.Trip.Event;

namespace Trips.Domain.Entities.Trip.Event;

public class Event : Entity
{
	public Guid Id { get; private set; }
	public Guid TripId { get; private set; }
	public string Name { get; private set; }
	public string Description { get; private set; }
	public string Address { get; private set; }
	public DateTime StartAt { get; private set; }
	public DateTime? EndAt { get; private set; }
	public Dictionary<string, string> Metadata { get; private set; }
	public Guid? CreatedBy { get; private set; }
	public DateTime CreatedAt { get; private set; }
	public DateTime UpdatedAt { get; private set; } = DateTime.UtcNow;

	private Event() { }

	public Event(
		Guid id,
		Guid tripId,
		string name,
		string description,
		string address,
		DateTime startAt,
		DateTime? endAt,
		Dictionary<string, string> metadata,
		Guid? createdBy,
		DateTime createdAt,
		DateTime updatedAt
	)
	{
		Id = id;
		TripId = tripId;
		Name = name;
		Description = description;
		Address = address;
		StartAt = startAt;
		EndAt = endAt;
		Metadata = metadata;
		CreatedBy = createdBy;
		CreatedAt = createdAt;
		UpdatedAt = updatedAt;
	}

	public static Event Create(
		Guid tripId,
		string name,
		string description,
		string address,
		DateTime startAt,
		DateTime? endAt,
		Dictionary<string, string> metadata,
		Guid? createdBy
	)
	{
		var tripEvent = new Event()
		{
			Id = Guid.CreateVersion7(),
			TripId = tripId,
			Name = name,
			Description = description,
			Address = address,
			StartAt = startAt,
			EndAt = endAt,
			Metadata = metadata,
			CreatedBy = createdBy,
			CreatedAt = DateTime.UtcNow,
			UpdatedAt = DateTime.UtcNow
		};

		tripEvent.RaiseDomainEvent(new EventCreatedDomainEvent(tripEvent.Id, tripEvent.TripId));

		return tripEvent;
	}

	public void Update(
		string name,
		string description,
		string address,
		DateTime startAt,
		DateTime? endAt,
		Dictionary<string, string> metadata
	)
	{
		Name = name;
		Description = description;
		Address = address;
		StartAt = startAt;
		EndAt = endAt;
		Metadata = metadata;

		UpdatedAt = DateTime.UtcNow;

		RaiseDomainEvent(new EventUpdatedDomainEvent(Id, TripId));
	}
}
