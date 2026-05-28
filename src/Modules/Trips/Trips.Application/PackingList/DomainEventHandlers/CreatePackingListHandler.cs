using Microsoft.Extensions.Logging;
using Trips.Domain.Events.Trip.Participant;
using Trips.Domain.Primitives;
using Trips.Domain.Repositories;

namespace Trips.Application.PackingList.DomainEventHandlers;

public sealed class CreatePackingListHandler : IDomainEventHandler<ParticipantJoinedDomainEvent>
{
	private readonly IUnitOfWork unitOfWork;
	private readonly ILogger<CreatePackingListHandler> logger;

	public CreatePackingListHandler(IUnitOfWork unitOfWork, ILogger<CreatePackingListHandler> logger)
	{
		this.unitOfWork = unitOfWork;
		this.logger = logger;
	}

	public async Task Handle(ParticipantJoinedDomainEvent domainEvent, CancellationToken cancellationToken)
	{
		var packingList = Domain.Entities.Trip.PackingList.PackingList.Create(
			domainEvent.TripId,
			domainEvent.UserId
		);

		var existingPackingList = await unitOfWork.PackingListRepository.FindPackingList(domainEvent.TripId, domainEvent.UserId);

		if (existingPackingList is not null)
		{
			return;
		}

		try
		{
			await unitOfWork.PackingListRepository.InsertPackingList(packingList);
		}
		catch (Exception ex)
		{
			logger.LogError(
				ex,
				"Failed to create packing list for new participant. Trip: {TripId}, User: {UserId}",
				domainEvent.TripId, domainEvent.UserId
			);
		}
	}
}
