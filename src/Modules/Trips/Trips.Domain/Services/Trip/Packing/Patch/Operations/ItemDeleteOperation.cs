namespace Trips.Domain.Services.Trip.Packing.Patch.Operations;

public record ItemDeleteOperation(
	Guid CategoryId,
	Guid ItemId
) : PackingPatchOperation;
