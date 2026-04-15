using Trips.Application.Abstractions;
using Trips.Domain.ValueObjects;

namespace Trips.Application.Trips.Queries.FindTripPermissions;

public sealed record FindTripPermissionsQuery(Guid TripId) : IQuery<IEnumerable<Permission>>;
