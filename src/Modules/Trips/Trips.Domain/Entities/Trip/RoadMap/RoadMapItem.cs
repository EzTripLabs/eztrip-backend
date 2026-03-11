using Trips.Domain.Primitives;

namespace Trips.Domain.Entities.Trip.RoadMap;

public class RoadMapItem : Entity
{
	public Guid Id { get; private set; }
	public Guid RoadMapId { get; private set; }
	public DateTime Date { get; private set; }
	public string Name { get; private set; }
	public TimeOnly ExpectedTime { get; private set; }
	public string? Address { get; private set; }
	public string? Description { get; private set; }
	public string? AvgCost { get; private set; }
	public DateTime CreatedAt { get; private set; }
	public DateTime UpdatedAt { get; private set; }

	private RoadMapItem() { }

	public RoadMapItem(
		Guid id,
		Guid roadMapId,
		DateTime date,
		string name,
		TimeOnly expectedTime,
		string? address,
		string? description,
		string? avgCost,
		DateTime createdAt,
		DateTime updatedAt
	)
	{
		Id = id;
		RoadMapId = roadMapId;
		Date = date;
		Name = name;
		ExpectedTime = expectedTime;
		Address = address;
		Description = description;
		AvgCost = avgCost;
		CreatedAt = createdAt;
		UpdatedAt = updatedAt;
	}

	public static RoadMapItem Create(
		Guid roadMapId,
		DateTime date,
		string name,
		TimeOnly expectedTime,
		string? address = null,
		string? description = null,
		string? avgCost = null
	)
	{
		return new RoadMapItem()
		{
			Id = Guid.CreateVersion7(),
			RoadMapId = roadMapId,
			Date = date,
			Name = name,
			ExpectedTime = expectedTime,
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
		TimeOnly expectedTime,
		string? address,
		string? description,
		string? avgCost)
	{
		Date = date;
		Name = name;
		ExpectedTime = expectedTime;
		Address = address;
		Description = description;
		AvgCost = avgCost;
		UpdatedAt = DateTime.UtcNow;
	}
}
