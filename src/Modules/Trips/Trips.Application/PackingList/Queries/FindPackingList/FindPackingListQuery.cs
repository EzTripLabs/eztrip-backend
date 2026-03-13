using Trips.Application.Abstractions;
using Trips.Domain.Aggregates.Trip.PackingList;

namespace Trips.Application.PackingList.Queries.FindPackingList;

public sealed record FindPackingListQuery(Guid TripId, Guid UserId) : IQuery<PackingListSummary>;
