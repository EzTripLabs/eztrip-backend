using Trips.Domain.Aggregates.Trip.Participant;

namespace Trips.Domain.Aggregates.Trip;

public class TripSummary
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

	// Orçamento pessoal do solicitante (null quando não há requester ou ele não definiu um).
	public ParticipantBudgetSummary? Budget { get; private set; }


	public TripSummary(
		Entities.Trip.Trip trip,
		IEnumerable<ParticipantSummary> participants,
		ParticipantBudgetSummary? budget = null
	)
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
		Budget = budget;
	}
}
