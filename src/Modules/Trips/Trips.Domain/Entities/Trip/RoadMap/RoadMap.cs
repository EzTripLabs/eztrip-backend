using Trips.Domain.Primitives;

namespace Trips.Domain.Entities.Trip.RoadMap;

public class RoadMap : Entity
{
	public Guid Id { get; private set; }
	public Guid TripId { get; private set; }
	public DateTime Date { get; private set; }
	public string Name { get; private set; }
	public string? Address { get; private set; }
	public string? Description { get; private set; }
	public string? AvgCost { get; private set; }
	public DateTime CreatedAt { get; private set; }
	public DateTime UpdatedAt { get; private set; }

	private RoadMap() { }

	public RoadMap(
		Guid id,
		Guid tripId,
		DateTime date,
		string name,
		string? address,
		string? description,
		string? avgCost,
		DateTime createdAt,
		DateTime updatedAt
	)
	{
		Id = id;
		TripId = tripId;
		Date = date;
		Name = name;
		Address = address;
		Description = description;
		AvgCost = avgCost;
		CreatedAt = createdAt;
		UpdatedAt = updatedAt;
	}

	public static RoadMap Create(
		Guid tripId,
		DateTime date,
		string name,
		string? address = null,
		string? description = null,
		string? avgCost = null
	)
	{
		return new RoadMap()
		{
			Id = Guid.CreateVersion7(),
			TripId = tripId,
			Date = date,
			Name = name,
			Address = address,
			Description = description,
			AvgCost = avgCost,
			CreatedAt = DateTime.UtcNow,
			UpdatedAt = DateTime.UtcNow
		};
	}

	public void Update(
		DateTime date,
		string name,
		string? address,
		string? description,
		string? avgCost)
	{
		Date = date;
		Name = name;
		Address = address;
		Description = description;
		AvgCost = avgCost;
		UpdatedAt = DateTime.UtcNow;
	}
}
