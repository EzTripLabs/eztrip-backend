using Microsoft.Extensions.Logging;
using Trips.Domain.Entities.Trip.Participant;
using Trips.Domain.Entities.Trip.Permissions;
using Trips.Domain.Repositories;

namespace Trips.Domain.Services.Trip.Participants;

public class ParticipantsManager
{
	private readonly ILogger logger;
	private readonly IUnitOfWork unitOfWork;

	public ParticipantsManager(ILogger logger, IUnitOfWork unitOfWork)
	{
		this.logger = logger;
		this.unitOfWork = unitOfWork;
	}

	public async Task<Participant> AddParticipant(
		Guid tripId,
		Guid userId
	)
	{
		try
		{
			var participant = Participant.CreateAsParticipant(tripId, userId);

			var tripPermissions = await unitOfWork.TripRepository.FindTripPermissons(tripId);

			var participantPermissions = ParticipantPermissions.CreateBasedOnTripPermission(participant.UserId, tripPermissions);

			await unitOfWork.ParticipantRepository.Insert(participant);

			await unitOfWork.ParticipantRepository.UpsertPermissions(participantPermissions);

			return participant;
		}
		catch (Exception ex)
		{
			logger.LogError(ex, "Failed to add participant to trip. TripId=({tripId}) UserId=({userId})", tripId, userId);

			throw;
		}
	}
}
