using Trips.Domain.Services.Trip.Packing.Patch.Payloads;

namespace Trips.Domain.Services.Trip.Packing.Patch.Operations;

public record TemplateApplyOperation(
	IEnumerable<TemplateCategory> Categories
) : PackingPatchOperation;

public record TemplateCategory(
	Guid Id,
	string Name,
	string? TemplateKey,
	short? SortOrder,
	IEnumerable<ItemPayload> Items
);
