using EzTrip.Api.Dtos.Trips;
using Trips.Domain.Entities.Trip;

namespace EzTrip.Api.Dtos.EmailInvitations;

public sealed class ValidateEmailInvitationResponse
{
	public TripPublicDto Trip { get; private set; }
	public string Email { get; private set; }
	public bool IsAccepted { get; private set; }
	public bool IsExpire { get; private set; }

	public ValidateEmailInvitationResponse(Trip trip, string email, bool isAccepted, bool isExpire)
	{
		Trip = new TripPublicDto(trip.Name, trip.Destination, trip.StartAt, trip.EndAt);
		Email = email;
		IsAccepted = isAccepted;
		IsExpire = isExpire;
	}
}
