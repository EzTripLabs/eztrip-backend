using Trips.Domain.ValueObjects;

namespace EzTrip.Api.Dtos.Permissions;

public sealed record GetTripPermissionsResponse(IEnumerable<Permission> Permissions);
