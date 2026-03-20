namespace Trips.Domain.Entities.Trip.PackingList;

public class PackingList
{
	public Guid Id { get; private set; }
	public Guid TripId { get; private set; }
	public Guid UserId { get; private set; }
	public int Version { get; private set; }
	public DateTime UpdatedAt { get; private set; }

	private PackingList() { }

	public PackingList(Guid id, Guid tripId, Guid userId, int version, DateTime updatedAt)
	{
		Id = id;
		TripId = tripId;
		UserId = userId;
		Version = version;
		UpdatedAt = updatedAt;
	}

	public static PackingList Create(Guid tripId, Guid userId)
	{
		return new PackingList
		{
			Id = Guid.CreateVersion7(),
			TripId = tripId,
			UserId = userId,
			Version = 0,
			UpdatedAt = DateTime.UtcNow
		};
	}

	public void UpdateVersion()
	{
		Version++;
		UpdatedAt = DateTime.UtcNow;
	}
}
