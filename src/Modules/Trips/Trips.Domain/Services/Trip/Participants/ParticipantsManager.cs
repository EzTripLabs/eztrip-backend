using Microsoft.Extensions.Logging;
using Trips.Domain.Entities.Trip.Participant;
using Trips.Domain.Entities.Trip.Permissions;
using Trips.Domain.Primitives;
using Trips.Domain.Repositories;

namespace Trips.Domain.Services.Trip.Participants;

public class ParticipantsManager
{
	private readonly ILogger logger;
	private readonly IUnitOfWork unitOfWork;
	private readonly List<IDomainEvent> domainEvents = new();

	public ParticipantsManager(ILogger logger, IUnitOfWork unitOfWork)
	{
		this.logger = logger;
		this.unitOfWork = unitOfWork;
	}

	public async Task<Participant> AddParticipant(Guid tripId, Guid userId)
	{
		try
		{
			var existingParticipant = await unitOfWork.ParticipantRepository.FindByTripIdAndUserId(tripId, userId);

			if (existingParticipant is not null && existingParticipant.Active)
			{
				throw new InvalidOperationException(
					"It's not possible to add the user to the trip because they are already a participant."
				);
			}

			var tripPermissions = await unitOfWork.TripRepository.FindTripPermissons(tripId);

			var participantPermissions = ParticipantPermissions.CreateBasedOnTripPermission(userId, tripPermissions);

			if (existingParticipant is not null && existingParticipant.Active is false)
			{
				existingParticipant.ReactivateOnTheTrip();

				await unitOfWork.ParticipantRepository.Update(existingParticipant);

				await unitOfWork.ParticipantRepository.UpsertPermissions(participantPermissions);

				domainEvents.AddRange(existingParticipant.GetDomainEvents());

				return existingParticipant;
			}

			var participant = Participant.CreateAsParticipant(tripId, userId);

			await unitOfWork.ParticipantRepository.Insert(participant);

			await unitOfWork.ParticipantRepository.UpsertPermissions(participantPermissions);

			domainEvents.AddRange(participant.GetDomainEvents());

			return participant;
		}
		catch (Exception ex)
		{
			logger.LogError(ex, "Failed to add participant to trip. TripId=({tripId}) UserId=({userId})", tripId, userId);

			throw;
		}
	}

	public List<IDomainEvent> GetDomainEvents() => domainEvents;
}
