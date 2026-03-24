using Trips.Domain.Services.Trip.Packing.Patch.Operations;

namespace EzTrip.Api.Dtos.PackingLists;

public sealed record PatchPackingListRequest(
	int BaseVersion,
	IEnumerable<PackingPatchOperation> Operations
);
