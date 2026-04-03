namespace EzTrip.Api.Dtos.Participants;

public sealed record GetParticipantPermissionsResponse(bool IsAdmin, Dictionary<string, string> Permissions);
