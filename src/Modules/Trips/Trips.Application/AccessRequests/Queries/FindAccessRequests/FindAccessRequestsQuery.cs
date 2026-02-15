using Trips.Application.Abstractions;
using Trips.Domain.Aggregates.Trip.Invitation;
using Trips.Domain.Entities.Trip.Invitation;

namespace Trips.Application.AccessRequests.Queries.FindAccessRequests;

public sealed record FindAccessRequestsQuery(Guid TripId) : IQuery<IEnumerable<AccessRequestSummary>>;
