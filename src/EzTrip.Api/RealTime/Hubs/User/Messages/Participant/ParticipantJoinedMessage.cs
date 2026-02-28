using Trips.Domain.Aggregates.Trip.Participant;

namespace EzTrip.Api.RealTime.Hubs.User.Messages.Participant;

public sealed record ParticipantJoinedMessage(
	ParticipantSummary ParticipantSummary
);
