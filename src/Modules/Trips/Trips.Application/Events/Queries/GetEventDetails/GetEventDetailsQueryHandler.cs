using Trips.Application.Abstractions;
using Trips.Domain.Aggregates.Trip.Event;
using Trips.Domain.Repositories;

namespace Trips.Application.Events.Queries.GetEventDetails;

public class GetEventDetailsQueryHandler : IQueryHandler<GetEventDetailsQuery, EventDetailsResult?>
{
	private readonly IUnitOfWork unitOfWork;

	public GetEventDetailsQueryHandler(IUnitOfWork unitOfWork) => this.unitOfWork = unitOfWork;

	public async Task<EventDetailsResult?> Handle(GetEventDetailsQuery request, CancellationToken cancellationToken)
	{
		var tripEvent = await unitOfWork.EventRepository.FindById(request.EventId).ConfigureAwait(false);

		if (tripEvent is null || tripEvent.TripId != request.TripId)
			return null;

		var participantsIds = await unitOfWork.EventParticipantRepository.FindUserIdsByEventId(tripEvent.Id).ConfigureAwait(false);

		var eventSummary = new EventSummary(tripEvent, participantsIds);

		var expenses = await unitOfWork.ExpenseRepository
			.FindByEventId(request.EventId, request.TripId, request.RequesterUserId)
			.ConfigureAwait(false);

		return new EventDetailsResult(eventSummary, expenses);
	}
}
