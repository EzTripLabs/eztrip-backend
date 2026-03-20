namespace Trips.Domain.Services.Trip.Packing.Patch.Payloads;

public record ItemPayload(
	Guid Id,
	string Title,
	bool Checked,
	short SortOrder
);
