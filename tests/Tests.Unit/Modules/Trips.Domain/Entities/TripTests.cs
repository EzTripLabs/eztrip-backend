using Trips.Domain.Entities.Trip;
using Trips.Domain.Events.Trip;

namespace Tests.Unit.Modules.Trips.Domain.Entities;

public class TripTests
{
	[Fact]
	public void Update_ShouldRaiseTripUpdatedDomainEvent()
	{
		var tripId = Guid.NewGuid();
		var trip = new Trip(
			tripId,
			"Old trip",
			"Old destination",
			new DateTime(2026, 5, 1, 0, 0, 0, DateTimeKind.Utc),
			new DateTime(2026, 5, 10, 0, 0, 0, DateTimeKind.Utc),
			false,
			Guid.NewGuid(),
			DateTime.UtcNow,
			DateTime.UtcNow,
			null
		);

		trip.Update(
			"New trip",
			"New destination",
			new DateTime(2026, 6, 1, 0, 0, 0, DateTimeKind.Utc),
			new DateTime(2026, 6, 10, 0, 0, 0, DateTimeKind.Utc)
		);

		var domainEvent = Assert.Single(trip.GetDomainEvents());
		var tripUpdatedDomainEvent = Assert.IsType<TripUpdatedDomainEvent>(domainEvent);

		Assert.Equal(tripId, tripUpdatedDomainEvent.TripId);
	}
}
