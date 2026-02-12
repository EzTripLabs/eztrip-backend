namespace EzTrip.Api.Dtos.Trips;

public sealed record GetParticipantPermissionsResponse(bool IsAdmin, Dictionary<string, string> Permissions);
