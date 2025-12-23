using Trips.Domain.ValueObjects;

namespace EzTrip.Api.Dtos.Trips;

public record CreateTripRequest(
	string Name,
	string Destination,
	DateTime StartAt,
	DateTime EndAt,
	IEnumerable<Permission> Permissions
);
