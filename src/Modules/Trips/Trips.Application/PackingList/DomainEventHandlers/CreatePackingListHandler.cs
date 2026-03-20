using Trips.Domain.Events.Trip.Participant;
using Trips.Domain.Primitives;
using Trips.Domain.Repositories;

namespace Trips.Application.PackingList.DomainEventHandlers;

public sealed class CreatePackingListHandler : IDomainEventHandler<ParticipantJoinedDomainEvent>
{
	private readonly IUnitOfWork unitOfWork;

	public CreatePackingListHandler(IUnitOfWork unitOfWork)
	{
		this.unitOfWork = unitOfWork;
	}

	public async Task Handle(ParticipantJoinedDomainEvent domainEvent, CancellationToken cancellationToken)
	{
		var packingList = Domain.Entities.Trip.PackingList.PackingList.Create(
			domainEvent.TripId,
			domainEvent.UserId
		);

		await unitOfWork.PackingListRepository.InsertPackingList(packingList);
	}
}
