namespace Trips.Domain.Aggregates.Trip.Event;

public class EventSummary
{
	public Guid Id { get; }
	public string Name { get; }
	public string Description { get; }
	public string Address { get; }
	public DateTime StartAt { get; }
	public DateTime? EndAt { get; }
	public Dictionary<string, string> Metadata { get; }
	public Guid? CreatedBy { get; }
	public IEnumerable<Guid> ParticipantsIds { get; }
	public IEnumerable<Guid> ExpensesIds { get; }

	public EventSummary(
		Entities.Trip.Event.Event tripEvent,
		IEnumerable<Guid> participantsIds,
		IEnumerable<Guid> expensesIds
	)
	{
		Id = tripEvent.Id;
		StartAt = tripEvent.StartAt;
		EndAt = tripEvent.EndAt;
		Name = tripEvent.Name;
		Address = tripEvent.Address;
		Description = tripEvent.Description;
		CreatedBy = tripEvent.CreatedBy;
		Metadata = tripEvent.Metadata;
		ParticipantsIds = participantsIds;
		ExpensesIds = expensesIds;
	}
}
