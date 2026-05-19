using Trips.Domain.Events.Trip;
using Trips.Domain.Primitives;

namespace Trips.Domain.Entities.Trip;

public class Trip : Entity
{
	public Guid Id { get; private set; }
	public string Name { get; private set; }
	public string Destination { get; private set; }
	public DateTime StartAt { get; private set; }
	public DateTime EndAt { get; private set; }
	public bool Finished { get; private set; }
	public Guid CreatedBy { get; private set; }
	public DateTime CreatedAt { get; private set; }
	public DateTime UpdatedAt { get; private set; }
	public DateTime? DeletedAt { get; private set; }

	private Trip() { }

	public Trip(
		Guid id,
		string name,
		string destination,
		DateTime startAt,
		DateTime endAt,
		bool finished,
		Guid createdBy,
		DateTime createdAt,
		DateTime updatedAt,
		DateTime? deletedAt
	)
	{
		Id = id;
		Name = name;
		Destination = destination;
		StartAt = startAt;
		EndAt = endAt;
		Finished = finished;
		CreatedBy = createdBy;
		CreatedAt = createdAt;
		UpdatedAt = updatedAt;
		DeletedAt = deletedAt;
	}

	public static Trip Create(string name, string destination, DateTime startAt, DateTime endAt, Guid userId)
	{
		return new Trip()
		{
			Id = Guid.CreateVersion7(),
			Name = name,
			Destination = destination,
			StartAt = startAt,
			EndAt = endAt,
			Finished = false,
			CreatedBy = userId,
			CreatedAt = DateTime.UtcNow,
			UpdatedAt = DateTime.UtcNow,
			DeletedAt = null
		};
	}

	public void Update(string name, string destination, DateTime startAt, DateTime endAt)
	{
		Name = name;
		Destination = destination;
		StartAt = startAt;
		EndAt = endAt;

		UpdatedAt = DateTime.UtcNow;

		RaiseDomainEvent(new TripUpdatedDomainEvent(Id));
	}

	public void MarkAsDeleted(Guid requesterUserId)
	{
		DeletedAt = DateTime.UtcNow;

		RaiseDomainEvent(new TripDeletedDomainEvent(
			Id,
			requesterUserId,
			Name
		));
	}
}
