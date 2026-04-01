using Trips.Domain.Primitives;

namespace Trips.Domain.Entities.Trip.Event;

public class Event : Entity
{
	public Guid Id { get; private set; }
	public Guid TripId { get; private set; }
	public DateTime StartAt { get; private set; }
	public DateTime? EndAt { get; private set; }
	public string Name { get; private set; }
	public string? Address { get; private set; }
	public string? Description { get; private set; }
	public Guid? CreatedBy { get; private set; }
	public string? LocationDetails { get; private set; }
	public DateTime CreatedAt { get; private set; }
	public DateTime UpdatedAt { get; private set; }

	private Event() { }

	public Event(
		Guid id,
		Guid tripId,
		DateTime startAt,
		DateTime? endAt,
		string name,
		string? address,
		string? description,
		Guid? createdBy,
		string? locationDetails,
		DateTime createdAt,
		DateTime updatedAt
	)
	{
		Id = id;
		TripId = tripId;
		StartAt = startAt;
		EndAt = endAt;
		Name = name;
		Address = address;
		Description = description;
		CreatedBy = createdBy;
		LocationDetails = locationDetails;
		CreatedAt = createdAt;
		UpdatedAt = updatedAt;
	}

	public static Event Create(
		Guid tripId,
		DateTime startAt,
		string name,
		string? address = null,
		string? description = null,
		DateTime? endAt = null,
		Guid? createdBy = null,
		string? locationDetails = null
	)
	{
		return new Event()
		{
			Id = Guid.CreateVersion7(),
			TripId = tripId,
			StartAt = startAt,
			EndAt = endAt,
			Name = name,
			Address = address,
			Description = description,
			CreatedBy = createdBy,
			LocationDetails = locationDetails,
			CreatedAt = DateTime.UtcNow,
			UpdatedAt = DateTime.UtcNow
		};
	}

	public void Update(
		DateTime startAt,
		string name,
		string? address,
		string? description,
		DateTime? endAt,
		string? locationDetails)
	{
		StartAt = startAt;
		EndAt = endAt;
		Name = name;
		Address = address;
		Description = description;
		LocationDetails = locationDetails;
		UpdatedAt = DateTime.UtcNow;
	}
}
