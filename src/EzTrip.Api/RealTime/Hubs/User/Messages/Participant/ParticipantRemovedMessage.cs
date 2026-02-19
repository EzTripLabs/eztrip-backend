using Trips.Domain.Aggregates.Trip.Participant;

namespace EzTrip.Api.RealTime.Hubs.User.Messages.Participant;

internal sealed record ParticipantRemovedMessage(
	ParticipantSummary ParticipantSummary
);
