namespace EzTrip.Api.Dtos.Trips;

public record TripPublicDto(
	string Name,
	string Destination,
	DateTime StartAt,
	DateTime EndAt
);
