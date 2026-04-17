namespace EzTrip.Api.RealTime.Hubs.User.Messages.Permission;

public sealed record PermissionsUpdatedMessage(
	Guid TripId,
	Guid UserId,
	IEnumerable<Trips.Domain.ValueObjects.Permission> Permissions
);
