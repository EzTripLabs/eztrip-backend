namespace EzTrip.Api.Dtos.Trips;

public record UpdateTripRequest(
	string Name,
	string Destination,
	DateTime StartAt,
	DateTime EndAt
);
