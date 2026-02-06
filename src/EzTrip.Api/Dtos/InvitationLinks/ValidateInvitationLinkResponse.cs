using Trips.Domain.Aggregates.Trip;
using Trips.Domain.Aggregates.User;

namespace EzTrip.Api.Dtos.InvitationLinks;

internal class ValidateInvitationLinkResponse
{
	public TripDto Trip { get; private set; }
	public IEnumerable<Avatar> Participants { get; private set; }
	
	public ValidateInvitationLinkResponse(TripSummary tripSummary)
	{
		Trip = new TripDto(tripSummary.Name, tripSummary.Destination, tripSummary.StartAt, tripSummary.EndAt);
		Participants = tripSummary.Participants.Select(p => p.Avatar);
	}
}

internal record TripDto(
	string Name,
	string Destination,
	DateTime StartAt,
	DateTime EndAt
);
