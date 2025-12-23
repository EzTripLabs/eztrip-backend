using Trips.Domain.Aggregates.Trip.Participant;
using Trips.Domain.Primitives;

namespace Trips.Domain.Entities.Trip;

public class TripSummary : Entity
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
	public IEnumerable<ParticipantSummary> Participants { get; private set; }


	public TripSummary(Trip trip, IEnumerable<ParticipantSummary> participants)
	{
		Id = trip.Id;
		Name = trip.Name;
		Destination = trip.Destination;
		StartAt = trip.StartAt;
		EndAt = trip.EndAt;
		Finished = trip.Finished;
		CreatedBy = trip.CreatedBy;
		CreatedAt = trip.CreatedAt;
		UpdatedAt = trip.UpdatedAt;
		Participants = participants;
	}
}
