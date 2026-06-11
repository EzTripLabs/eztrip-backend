using Trips.Application.Abstractions;
using Trips.Domain.Aggregates.Trip.Event;
using Trips.Domain.Repositories;

namespace Trips.Application.Events.Queries.GetEventsByTripId;

public class GetEventsByTripIdQueryHandler : IQueryHandler<GetEventsByTripIdQuery, IEnumerable<EventSummary>>
{
	private readonly IUnitOfWork unitOfWork;

	public GetEventsByTripIdQueryHandler(IUnitOfWork unitOfWork)
	{
		this.unitOfWork = unitOfWork;
	}

	public async Task<IEnumerable<EventSummary>> Handle(GetEventsByTripIdQuery request, CancellationToken cancellationToken)
	{
		var events = await unitOfWork.EventRepository.FindByTripId(request.TripId);

		var result = new List<EventSummary>();

		foreach (var tripEvent in events)
		{
			var participantsIds = await unitOfWork.EventParticipantRepository.FindUserIdsByEventId(tripEvent.Id);

			var expensesIds = await unitOfWork.EventRepository.FindEventExpensesIds(tripEvent.Id);

			result.Add(new EventSummary(tripEvent, participantsIds, expensesIds));
		}

		return result;
	}
}
