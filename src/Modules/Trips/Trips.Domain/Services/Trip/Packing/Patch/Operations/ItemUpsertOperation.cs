using Trips.Domain.Services.Trip.Packing.Patch.Payloads;

namespace Trips.Domain.Services.Trip.Packing.Patch.Operations;

public record ItemUpsertOperation(
	Guid CategoryId,
	ItemPayload Item
) : PackingPatchOperation;
