namespace EzTrip.Api.Dtos.Events;

public sealed record AddEventParticipantsRequest(List<Guid> UserIds);
