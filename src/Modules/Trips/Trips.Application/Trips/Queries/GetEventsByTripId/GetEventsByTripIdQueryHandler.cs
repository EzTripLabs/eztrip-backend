using Trips.Application.Abstractions;
using Trips.Domain.Entities.Trip.Event;
using Trips.Domain.Repositories;

namespace Trips.Application.Trips.Queries.GetEventsByTripId;

public class GetEventsByTripIdQueryHandler : IQueryHandler<GetEventsByTripIdQuery, IEnumerable<EventWithParticipants>>
{
	private readonly IUnitOfWork unitOfWork;

	public GetEventsByTripIdQueryHandler(IUnitOfWork unitOfWork)
	{
		this.unitOfWork = unitOfWork;
	}

	public async Task<IEnumerable<EventWithParticipants>> Handle(GetEventsByTripIdQuery request, CancellationToken cancellationToken)
	{
		var events = await unitOfWork.EventRepository.FindByTripId(request.TripId);
		var result = new List<EventWithParticipants>();

		foreach (var ev in events)
		{
			var participantIds = await unitOfWork.EventParticipantRepository.FindUserIdsByEventId(ev.Id);
			result.Add(new EventWithParticipants(ev, participantIds));
		}

		return result;
	}
}

public record EventWithParticipants(Event Event, IEnumerable<Guid> ParticipantIds);
