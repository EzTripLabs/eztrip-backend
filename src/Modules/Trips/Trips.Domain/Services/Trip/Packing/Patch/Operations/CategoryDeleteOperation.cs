namespace Trips.Domain.Services.Trip.Packing.Patch.Operations;

public record CategoryDeleteOperation(
	Guid CategoryId
) : PackingPatchOperation;
